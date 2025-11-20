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
            _MainProductsRepository = MainProductsRepository;
        }





        public List<MainProductsDto> MainProducts(MainProductsFilterDto dto)
        {
            var q = _MainProductsRepository.Query();

            if (dto != null)
            {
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

        public async Task<(bool Success, string Message)> Creat(CreatMainProductsDto dto)
        {

            if (dto == null)
            {
                return (false, "please enter all the required data");
            }
            if (string.IsNullOrEmpty(dto.Name))
            {
                return (false, "please enter all the required data");
            }
            if (await _MainProductsRepository.Any(x => x.Name.Trim().Equals(dto.Name.Trim())))
            {
                return (false, "The Name already exist ");
            }


            MainProduct mp = new MainProduct() { Name = dto.Name, Description = dto.Description, CreatedDate = DateTime.Now, CreatedBy = "admain" };
            _MainProductsRepository.Add(mp);
            await _MainProductsRepository.SaveAsync();
            return (true, "Add Success");


        }


        public async Task<(bool Success, string Message)> Edit(EditMainProductsDto dto)
        {

            if (dto == null)
            {
                return (false, "please enter all the required data");
            }
            if (string.IsNullOrEmpty(dto.Name))
            {
                return (false, "please enter all the required data");
            }
            if (await _MainProductsRepository.Any(x => x.Id!=dto.Id && x.Name.Trim().Equals(dto.Name.Trim())))
            {
                return (false, "The Name already exist ");
            }
            var mainProduct=_MainProductsRepository.Query().FirstOrDefault(a=> a.Id==dto.Id);
            if (mainProduct == null) {
                return (false, "proudct is not exist");
            }
            mainProduct.Name=dto.Name;
            mainProduct.Description = dto.Description;
            _MainProductsRepository.Update(mainProduct);
            await _MainProductsRepository.SaveAsync();
            return (true, "Add Success");


        }


    }

}