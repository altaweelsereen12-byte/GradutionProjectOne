using GraduationProjectDomain;
using GraduationProjectDomain.Dtos;
using GraduationProjectDomain.Dtos.GraduationProjectDomain.Dtos;
using GraduationProjectDomain.Entity;
using GraduationProjectInfastructure.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ControlPanleAPI.Controllers
{
    // ══════════════════════════════════════════════════════════════
    //  ServiceRequestsController
    //  يتحكم بطلبات الخدمات من منظور مقدّم الخدمة (Provider)
    //
    //  Endpoints:
    //    GET  api/ServiceRequests/my-requests         ← كل الطلبات الواردة
    //    PUT  api/ServiceRequests/update-status/{id}  ← تغيير حالة طلب
    // ══════════════════════════════════════════════════════════════
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]   // يجب تسجيل الدخول
    public class ServiceRequestsController : ControllerBase
    {
        private readonly IRepository<OrderItem> _orderItemRepo;
        private readonly IRepository<Order> _orderRepo;
        private readonly IRepository<ServiceOffering> _serviceRepo;
        private readonly IUnitOfWork _unitOfWork;

        public ServiceRequestsController(
            IRepository<OrderItem> orderItemRepo,
            IRepository<Order> orderRepo,
            IRepository<ServiceOffering> serviceRepo,
            IUnitOfWork unitOfWork)
        {
            _orderItemRepo = orderItemRepo;
            _orderRepo = orderRepo;
            _serviceRepo = serviceRepo;
            _unitOfWork = unitOfWork;
        }

        // ── Helper: قراءة userId من JWT ──────────────────────────
        private int GetUserId() =>
            int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)
                      ?? User.FindFirstValue("sub")
                      ?? "0");

        // ══════════════════════════════════════════════════════════
        //  GET api/ServiceRequests/my-requests
        //  جلب كل طلبات الخدمات الواردة على مقدّم الخدمة الحالي
        // ══════════════════════════════════════════════════════════
        [HttpGet("my-requests")]
        public async Task<IActionResult> GetMyRequests()
        {
            var providerId = GetUserId();

            var requests = await _orderItemRepo.Query()
                // فقط أيتمز مرتبطة بخدمات تعود لهذا المزوّد
                .Where(oi => oi.ServiceOfferingId != null
                          && oi.ServiceOffering!.ProviderId == providerId)
                .OrderByDescending(oi => oi.Order.CreatedAt)
                .Select(oi => new ServiceRequestForProviderDto
                {
                    OrderItemId = oi.Id,
                    OrderId = oi.OrderId,
                    OrderNumber = oi.Order.OrderNumber.ToString(),
                    ServiceOfferingId = oi.ServiceOfferingId!.Value,
                    ServiceTitle = oi.ServiceOffering!.Title,
                    ServiceCategory = oi.ServiceOffering.Category,
                    UnitPrice = oi.UnitPrice,
                    Quantity = oi.Quantity,
                    Notes = oi.Notes,
                    OrderStatus = oi.Order.Status ?? 1,
                    CreatedAt = oi.Order.CreatedAt,
                    CancelReason = oi.Order.CancelReason,
                    CustomerName = oi.Order.User.FirstName + " " + oi.Order.User.LastName,
                    CustomerEmail = oi.Order.User.Email,
                    CustomerPhone = oi.Order.User.MobileNumber,
                    ShippingAddress = oi.Order.ShoppingAddress,
                    DeliveryInstructions = oi.Order.DeliveryInstructions,
                    ServiceStatus=oi.ServiceStatus,
                    ServiceCancelAt=oi.CancelledAt,
                    ServiceCancelReason=oi.CancelReason
                    

                })
                .ToListAsync();

            return Ok(requests);
        }

        // ══════════════════════════════════════════════════════════
        //  PUT api/ServiceRequests/update-status/{orderId}
        //  مقدّم الخدمة يغيّر حالة الأوردر المرتبط بخدمته
        //  (نغيّر حالة الـ Order كاملاً لأن الأوردر = طلب خدمة واحدة عادةً)
        // ══════════════════════════════════════════════════════════
        [HttpPut("update-status/{orderId}/{serviceId}")]
        public async Task<IActionResult> UpdateStatus(
            int orderId,int? serviceId,
            [FromBody] UpdateServiceOrderStatusDto dto)
        {
            var providerId = GetUserId();

            // تأكّد أن الأوردر يحتوي على خدمة تعود لهذا المزوّد
            var belongs = await _orderItemRepo.Query()
                .AnyAsync(oi => oi.OrderId == orderId
                             && oi.ServiceOfferingId != null
                             && oi.ServiceOffering!.ProviderId == providerId);

            if (!belongs)
                return Forbid(); // ليس مزوّد هذه الخدمة

            var order = await _orderRepo.Query()
                .FirstOrDefaultAsync(o => o.Id == orderId);

            if (order == null) return NotFound();

            // لا تسمح بتغيير حالة أوردر ملغي أو مسلّم
            if (order.Status == (int)OrderStatus.Cancelled || order.Status == (int)OrderStatus.Delivered)
                return BadRequest(new { message = "Cannot change status of a completed/cancelled order." });
            if (serviceId.HasValue) {
                var service = _orderItemRepo.Query().Where(x => x.ServiceOfferingId == serviceId&& x.OrderId==order.Id).FirstOrDefault();
               
                if (service == null) return NotFound(); 

                if(service.ServiceStatus.HasValue && ( service.ServiceStatus.Value == (int)OrderStatus.Delivered||service.ServiceStatus== (int)OrderStatus.Cancelled))
                    return BadRequest(new { message = "Cannot change status of a completed/cancelled service." });

                if(dto.Status==(int)OrderStatus.Delivered && order.Status== (int)OrderStatus.ProductDeliveredWaitingServiceDone)
                    order.Status = (int)OrderStatus.Delivered;

                service.ServiceStatus = dto.Status;
                service.UpdatedAt = DateTime.UtcNow;

                if (dto.Status == 5) // Cancelled
                {
                    service.CancelReason = dto.CancelReason;
                    service.CancelledAt = DateTime.UtcNow;
                    service.CancelledBy = "Provider";
                }

                _orderRepo.Update(order);
                _orderItemRepo.Update(service);


            }

            await _unitOfWork.SaveChangesAsync();

            return Ok(new { success = true, message = "Status updated successfully." });
        }
    }
}