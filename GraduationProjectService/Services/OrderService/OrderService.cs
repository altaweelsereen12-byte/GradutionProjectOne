using GraduationProjectDomain;
using GraduationProjectDomain.Dtos;
using GraduationProjectDomain.Entity;
using GraduationProjectInfastructure.Interface;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProjectService.Services.OrderService
{
    public class OrderService : IOrderService
    {
        private readonly IRepository<Order> _orderRepository;
        private readonly IRepository<ProductVariant> _ProductVariantRepository;

        public OrderService(IRepository<Order> orderRepository,
            IRepository<ProductVariant> ProductVariantRepository)
        {
            _orderRepository = orderRepository;
            _ProductVariantRepository = ProductVariantRepository;
        }



        public async Task<CreateOrderResponseDto> CreateOrderAsync(CreateOrderRequestDto request)
        {
            if (request.Items == null || !request.Items.Any())
                throw new Exception("Order must contain at least one item");

            // 1️⃣ جلب كل الـ Variants المطلوبة
            var variantIds = request.Items.Select(i => i.ProductVariantId).ToList();

            var variants = await _ProductVariantRepository.Query()
                .Include(v => v.Product)
                .Where(v => variantIds.Contains(v.Id))
                .ToListAsync();

            if (variants.Count != variantIds.Count)
                throw new Exception("One or more product variants not found");

            // 2️⃣ إنشاء Order
            var order = new Order
            {
                OrderNumber = Guid.NewGuid(),
                UserId = request.UserId,
                RejonId = request.RejonId,
                ShoppingAddress = request.ShoppingAddress,
                OrderDate = DateOnly.FromDateTime(DateTime.UtcNow),
                Currency = request.Currency,
                Status = 1, // Pending
                PayMethod = request.PayMethod,
                CreatedAt = DateTime.UtcNow
            };

            decimal totalAmount = 0;

            // 3️⃣ إنشاء OrderItems
            foreach (var item in request.Items)
            {
                var variant = variants.First(v => v.Id == item.ProductVariantId);

                if (variant.Quantity < item.Quantity)
                    throw new Exception($"Insufficient stock for SKU: {variant.SKU}");

                var subTotal = variant.Price * item.Quantity;

                var orderItem = new OrderItem
                {
                    ProductVariantId = variant.Id,
                    ProductName = variant.Product.Name,
                    UnitPrice = variant.Price,
                    Quantity = item.Quantity,
                    SubTotal = subTotal
                };

                order.OrderItems.Add(orderItem);

                totalAmount += subTotal;

                // 4️⃣ خصم الكمية من المخزون
                variant.Quantity -= item.Quantity;
            }

            order.TotalAmount = totalAmount;

            // 5️⃣ حفظ كل شيء Transaction

            try
            {
                _orderRepository.Add(order);
                await _orderRepository.SaveAsync();

            }
            catch
            {
                throw;
            }

            // 6️⃣ Response
            return new CreateOrderResponseDto
            {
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

                var variants = await _ProductVariantRepository.Query()  
                    .Where(v => variantIds.Contains(v.Id))
                    .ToListAsync();

                foreach (var item in order.OrderItems)
                {
                    var variant = variants.First(v => v.Id == item.ProductVariantId);
                    variant.Quantity += item.Quantity;
                }
            }

            order.Status = request.Status;
            order.UpdatedAt = DateTime.UtcNow;

            await _ProductVariantRepository.SaveAsync();
             _orderRepository.Update(order);
            await _orderRepository.SaveAsync();

        }

    }



}

