using GraduationProjectDomain.Dtos;
using GraduationProjectDomain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProjectService.Services.ProductsServices
{
    public interface IProductsService
    {
        List<MainProductsDto> MainProducts(MainProductsFilterDto dto);

        Task<(bool Success, string Message)> Creat(CreatMainProductsDto dto);
        Task<(bool Success, string Message)> Edit(EditMainProductsDto dto);
        Task<Product> CreateProductAsync(ProductCreateDto dto);
        Task<Product> UpdateProductAsync(ProductCreateDto dto);
        Task<(List<ProductResultItemDto>, int)> SearchProductsAsync(ProductSearchDto dto);
        Task<(bool Success, string Message)> Delete(int id);
        Task<List<SubProduct>> ListByMainProductAsync(int? mainProductId);
        Task<(bool Success, string Message)> AddsubpeoductAsync(SubProductDto dto);
        Task<(bool Success, string Message)> EditsubproductAsync(SubProductDto dto);
        Task<(bool Success, string Message)> DeleteSubProduct(int id);
        Task<(List<Product>, int)> SearchProductsAsyncUser(ProductSearchDto dto);


    }
}
