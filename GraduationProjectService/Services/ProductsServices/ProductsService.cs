using GraduationProjectDomain.Dtos;
using GraduationProjectDomain.Entity;
using GraduationProjectInfastructure.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProjectService.Services.ProductsServices
{
    public class ProductsService : IProductsService
    {
        private readonly IRepository<MainProduct> _MainProductsRepository;



        public ProductsService(IRepository<MainProduct> MainProductsRepository)
        {
            _MainProductsRepository =  MainProductsRepository;
        }




    
        public List<MainProductsDto> MainProducts(MainProductsFilterDto dto)
        {
            var q = _MainProductsRepository.Query();

            if (dto != null) {
                if (!string.IsNullOrEmpty(dto.Name))
                    q = q.Where(x => x.Name.Equals(dto.Name.Trim()));
            }

            return q.Select(a => new MainProductsDto
            {
                Name = a.Name,
                Description = a.Description,
                Id = a.Id,
            }).ToList();

        }
    }
}
