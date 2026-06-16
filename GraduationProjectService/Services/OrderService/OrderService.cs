using GraduationProjectDomain;
using GraduationProjectDomain.Dtos;
using GraduationProjectDomain.Entity;
using GraduationProjectInfastructure.Interface;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProjectService.Services.OrderService
{
    public class OrderService : IOrderService
    {
        private readonly IRepository<Order> _orderRepository;
        private readonly IRepository<ProductVariant> _ProductVariantRepository;
        private readonly IRepository<ServiceOffering> _serviceOfferingRepository;
        private readonly IRepository<CartItem> _CartItemRepository;
        private readonly IRepository<Cart> _CartRepository;
        private readonly IRepository<OrderItem> _OrderItemRepository;
        private readonly IUnitOfWork _unitOfWork;

        public OrderService(IRepository<Order> orderRepository,
            IRepository<ProductVariant> ProductVariantRepository,
            IRepository<ServiceOffering> serviceOfferingRepository,
            IRepository<CartItem> cartItemRepository,
            IRepository<Cart> cartRepository,
            IRepository<OrderItem> orderItemRepository,
            IUnitOfWork unitOfWork)
        {
            _orderRepository = orderRepository;
            _ProductVariantRepository = ProductVariantRepository;
            _CartItemRepository = cartItemRepository;
            _CartRepository = cartRepository;
            _unitOfWork = unitOfWork;
            _serviceOfferingRepository = serviceOfferingRepository;
            _OrderItemRepository=orderItemRepository;
        }



        public async Task<CreateOrderResponseDto> CreateOrderAsync(CreateOrderRequestDto request)
        {
            if (request.Items == null || !request.Items.Any())
                return new CreateOrderResponseDto
                {
                    Success = false,
                    Message = "Order must contain at least one item",
                };

            // ── 1️⃣ جلب Variants ──────────────────────────────────────────────
            var variantIds = request.Items
                .Where(i => i.ProductVariantId.HasValue)
                .Select(i => i.ProductVariantId!.Value)
                .ToList();

            List<ProductVariant> variants = new();

            if (variantIds.Any())
            {
                variants = await _ProductVariantRepository.Query()
                    .Include(v => v.Product)
                    .Where(v => variantIds.Contains(v.Id))
                    .ToListAsync();

                if (variants.Count != variantIds.Count)
                    return new CreateOrderResponseDto
                    {
                        Success = false,
                        Message = "One or more product variants not found",
                    };
            }

            // ── 2️⃣ جلب ServiceOfferings ──────────────────────────────────────
            var serviceIds = request.Items
                .Where(i => i.serviceItem!=null && i.serviceItem.serviceOfferingId.HasValue)
                .Select(i => i.serviceItem.serviceOfferingId!.Value)
                .ToList();

            List<ServiceOffering> serviceOfferings = new();

            if (serviceIds.Any())
            {
                serviceOfferings = await _serviceOfferingRepository.Query()
                    .Where(s => serviceIds.Contains(s.Id))
                    .ToListAsync();

                if (serviceOfferings.Count != serviceIds.Count)
                    return new CreateOrderResponseDto
                    {
                        Success = false,
                        Message = "One or more service offerings not found",
                    };
            }

            // ── 3️⃣ التحقق إن كل item عنده على الأقل واحد ────────────────────
            foreach (var item in request.Items)
            {
                if (!item.ProductVariantId.HasValue && (item.serviceItem!=null &&!item.serviceItem.serviceOfferingId.HasValue))
                    return new CreateOrderResponseDto
                    {
                        Success = false,
                        Message = "Each order item must have either a ProductVariantId or a ServiceOfferingId",
                    };
            }

            // ── 4️⃣ إنشاء Order ───────────────────────────────────────────────
            var order = new Order
            {
                OrderNumber = Guid.NewGuid(),
                UserId = request.UserId,
                State = request.State,
                Postal = request.Postal,
                OrderNote = request.OrderNote,
                ShoppingAddress = request.ShoppingAddress,
                Latitude = request.Latitude,
                Longitude = request.Longitude,
                LocationAddress = request.LocationAddress,
                DeliveryInstructions = request.DeliveryInstructions,
                OrderDate = DateOnly.FromDateTime(DateTime.UtcNow),
                Currency = 1,   // JD
                Status = 1,   // Pending
                PayMethod = 1,   // Cash on delivery
                CreatedAt = DateTime.UtcNow
            };

            decimal totalAmount = 0;

            // ── 5️⃣ إنشاء OrderItems ──────────────────────────────────────────
            foreach (var item in request.Items)
            {
                // ── حالة المنتج ──────────────────────────────────────────────
                if (item.ProductVariantId.HasValue)
                {
                    var variant = variants.First(v => v.Id == item.ProductVariantId!.Value);

                    if (variant.Quantity < item.Quantity)
                        return new CreateOrderResponseDto
                        {
                            Success = false,
                            Message = $"Insufficient stock for product: {variant.Product.Name}",
                        };

                    var subTotal = variant.Price * (item.Quantity ?? 0);

                    order.OrderItems.Add(new OrderItem
                    {
                        ProductVariantId = variant.Id,
                        ServiceOfferingId = null,
                        ProductName = variant.Product.Name,
                        UnitPrice = variant.Price,
                        Quantity = item.Quantity ?? 0,
                        SubTotal = subTotal,
                        Notes = item.Notes
                    });

                    variant.Quantity -= item.Quantity ?? 0;
                    totalAmount += subTotal;
                }

                // ── حالة الخدمة (أو كلاهما: تُضاف كـ item ثاني منفصل) ───────
                if (item.serviceItem!=null&&item.serviceItem.serviceOfferingId.HasValue)
                {
                    var service = serviceOfferings.FirstOrDefault(s => s.Id == item.serviceItem.serviceOfferingId!.Value);
                    var subTotal = service.Price * (item.Quantity ?? 1);

                    order.OrderItems.Add(new OrderItem
                    {
                        ProductVariantId = null,
                        ServiceOfferingId = service.Id,
                        ProductName = service.Title,
                        UnitPrice = service.Price,
                        Quantity = item.Quantity ?? 1,
                        SubTotal = subTotal,
                        Notes = item.Notes,                                       
                        ServiceStatus = 1,   // Pending

                    });

                    totalAmount += subTotal;
                }
            }

            order.TotalAmount = totalAmount;

            // ── 6️⃣ إلغاء الكارت ─────────────────────────────────────────────
            try
            {
                var cart = _CartRepository.Query()
                    .Where(x => x.UserId == request.UserId && x.IsActive)
                    .FirstOrDefault();

                if (cart != null)
                {
                    cart.IsActive = false;
                    _CartRepository.Update(cart);
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            // ── 7️⃣ الحفظ ─────────────────────────────────────────────────────
            _orderRepository.Add(order);
            await _unitOfWork.SaveChangesAsync();

            // ── 8️⃣ الرد ──────────────────────────────────────────────────────
            return new CreateOrderResponseDto
            {
                Success = true,
                Message = "Order Created Successfully",
                OrderId = order.Id,
                OrderNumber = order.OrderNumber,
                TotalAmount = order.TotalAmount
            };
        }
        public async Task UpdateOrderStatusAsync(
    int orderId,
    UpdateOrderStatusDto request,
    string updatedBy)
        {
            var order = await _orderRepository.Query()
                .Include(o => o.OrderItems)
                .ThenInclude(x=>x.ServiceOffering)
                .FirstOrDefaultAsync(o => o.Id == orderId);

            if (order == null)
                throw new Exception("Order not found");

            // لا يمكن التعديل على الطلبات المكتملة أو الملغاة
            if (order.Status == (int)OrderStatus.Delivered ||
                order.Status == (int)OrderStatus.Cancelled)
                throw new Exception("Order status cannot be changed");

            // في حالة الإلغاء
            if (request.Status == (int)OrderStatus.Cancelled)
            {
                if (string.IsNullOrWhiteSpace(request.CancelReason))
                    throw new Exception("Cancel reason is required");

                order.CancelledAt = DateTime.UtcNow;
                order.CancelledBy = updatedBy;
                order.CancelReason = request.CancelReason;

                // 🔁 إرجاع الكميات للمخزون
                var variantIds = order.OrderItems
                    .Where(i => i.ProductVariantId != null)
                    .Select(i => i.ProductVariantId!.Value)
                    .ToList();

                var serviceIds = order.OrderItems.Where(i => i.ServiceOfferingId != null)
                    .Select(i => i.ServiceOfferingId!.Value)
                    .ToList();
                if (serviceIds != null && serviceIds.Count > 0)
                {
                    var services = await _serviceOfferingRepository.Query()
                       .Where(v => serviceIds.Contains(v.Id))
                       .ToListAsync();

                    foreach (var item in order.OrderItems)
                    {
                        if (item.ServiceOfferingId.HasValue)
                        {
                            var service = services?.First(v => v.Id == item.ServiceOfferingId);

                            item.ServiceStatus = (int)OrderStatus.Cancelled;
                            _OrderItemRepository.Update(item);  
                        }
                    }
                }
                if (variantIds != null && variantIds.Count > 0)
                {
                    var variants = await _ProductVariantRepository.Query()
                        .Where(v => variantIds.Contains(v.Id))
                        .ToListAsync();

                    foreach (var item in order.OrderItems)
                    {
                        if (item.ProductVariantId.HasValue)
                        {
                            var variant = variants?.First(v => v.Id == item.ProductVariantId);
                            variant.Quantity += item.Quantity;

                            _ProductVariantRepository.Update(variant);
                        }
                    }
                }

            }
            if (order.OrderItems.
              Any(x => x.ServiceOfferingId.HasValue && x.ServiceStatus.HasValue&& x.ServiceStatus!=(long) OrderStatus.Delivered&&x.ServiceStatus!=(long) OrderStatus.Cancelled))
            {
                
                order.Status =(int) OrderStatus.ProductDeliveredWaitingServiceDone;
            }
            else { 
            order.Status = request.Status; }
            order.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.SaveChangesAsync();
            _orderRepository.Update(order);
            await _unitOfWork.SaveChangesAsync();

        }



        // =======================
        // ADD TO CART
        // =======================
        public async Task<(bool Success, string Message)> AddToCartAsync(int userId, int productVariantId, int quantity)
        {
            if (quantity <= 0)
                return (false, "The quantity is incorrect.");

            var variant = await _ProductVariantRepository.Query()
                .FirstOrDefaultAsync(v => v.Id == productVariantId);

            if (variant == null)
                return (false, "Product not available");

            if (variant.Quantity < quantity)
                return (false, "The requested quantity is not available.");

            var cart = await _CartRepository.Query()
                .Include(c => c.CartItems)
                .FirstOrDefaultAsync(c => c.UserId == userId && c.IsActive);

            if (cart == null)
            {
                cart = new Cart
                {
                    UserId = userId,
                    IsActive = true
                };

                _CartRepository.Add(cart);
                await _unitOfWork.SaveChangesAsync();
            }

            var cartItem = cart.CartItems
                .FirstOrDefault(ci => ci.ProductVariantId == productVariantId);

            if (cartItem != null)
            {
                if (variant.Quantity < cartItem.Quantity + quantity)
                    return   (false, "The available quantity exceeded");

                cartItem.Quantity += quantity;
            }
            else
            {
                cart.CartItems.Add(new CartItem
                {
                    ProductVariantId = productVariantId,
                    Quantity = quantity,
                    UnitPrice = variant.Price
                });
            }
           // _CartItemRepository.Add(cartItem);
            _CartRepository.Update(cart);
            await _unitOfWork.SaveChangesAsync();
            return (true, "Added to cart");
        }

        // =======================
        // REMOVE FROM CART
        // =======================
        public async Task<(bool Success, string Message)> RemoveFromCartAsync(int userId, int cartItemId)
        {
            var cart = await _CartRepository.Query()    
                .Include(c => c.CartItems)
                .FirstOrDefaultAsync(c => c.UserId == userId && c.IsActive);

            if (cart == null)
                return (false,"cart not exisit");

            var item = cart.CartItems
                .FirstOrDefault(ci => ci.Id == cartItemId);

            if (item == null)
                return (false, "item not exist");

            //cart.CartItems.Remove(item);
            _CartItemRepository.Delete(item);
            if (!cart.CartItems.Any())
            {
                cart.IsActive = false; // اختياري
            }
             _CartRepository.Update(cart);
            await _unitOfWork.SaveChangesAsync();

            return (false, "item has been deleted successfully");
        }
    }



}

