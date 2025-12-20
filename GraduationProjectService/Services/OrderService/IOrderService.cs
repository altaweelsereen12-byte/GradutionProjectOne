using GraduationProjectDomain.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProjectService.Services.OrderService
{
    public interface IOrderService
    {
         Task<CreateOrderResponseDto> CreateOrderAsync(CreateOrderRequestDto request);
        Task UpdateOrderStatusAsync(int orderId, UpdateOrderStatusDto request, string updatedBy);
        Task<(bool Success, string Message)> AddToCartAsync(int userId, int productVariantId, int quantity);
        Task<(bool Success, string Message)> RemoveFromCartAsync(int userId, int cartItemId);

    }
}
