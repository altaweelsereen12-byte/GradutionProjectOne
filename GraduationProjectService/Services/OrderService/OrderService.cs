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
        private readonly IRepository<CartItem> _CartItemRepository;
        private readonly IRepository<Cart> _CartRepository;
        private readonly IUnitOfWork _unitOfWork;

        public OrderService(IRepository<Order> orderRepository,
            IRepository<ProductVariant> ProductVariantRepository,
            IRepository<CartItem> cartItemRepository,
            IRepository<Cart> cartRepository,
            IUnitOfWork unitOfWork)
        {
            _orderRepository = orderRepository;
            _ProductVariantRepository = ProductVariantRepository;
            _CartItemRepository = cartItemRepository;
            _CartRepository = cartRepository;
            _unitOfWork = unitOfWork;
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
                State = request.State,
                Postal = request.Postal,
                OrderNote = request.OrderNote,
                ShoppingAddress = request.ShoppingAddress,
                OrderDate = DateOnly.FromDateTime(DateTime.UtcNow),
                Currency = 1,//jd,
                Status = 1, // Pending
                PayMethod = 1,//cach on dellivery
                CreatedAt = DateTime.UtcNow
            };

            decimal totalAmount = 0;

            // 3️⃣ إنشاء OrderItems
            foreach (var item in request.Items)
            {
                var variant = variants.First(v => v.Id == item.ProductVariantId);

                if (variant.Quantity < item.Quantity)
                    return new CreateOrderResponseDto
                    {
                        Success = false,
                        Message = "Order Created Successfully",
                      
                    };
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
                var cart = _CartRepository.Query().Where(x => x.UserId == request.UserId && x.IsActive).FirstOrDefault();
      
                if (cart != null)
                    cart.IsActive = false;
                _CartRepository.Update(cart);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message) ;
            }

            _orderRepository.Add(order);

            await _unitOfWork.SaveChangesAsync();

            // 6️⃣ Response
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

                    _ProductVariantRepository.Update(variant);
                }
            }

            order.Status = request.Status;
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

