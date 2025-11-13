using GraduationProjectDomain.Dtos;
using GraduationProjectDomain.Entity;
using GraduationProjectInfastructure.Interface;
using GraduationProjectService.Services.ProductsServices;
using Microsoft.AspNetCore.Mvc;

namespace ControlPanleAPI.Controllers
{
    [Route("api/[controller]/")]
    public class ProductsController : Controller
    {
        private readonly IProductsService _ProductsService;

    


    public ProductsController(IProductsService ProductsService) {

            _ProductsService = ProductsService;
        }

        [HttpPost]
        [Route("listProducts")]//name api
        public List<MainProductsDto> post
            (MainProductsFilterDto dto)
        {
            return _ProductsService.MainProducts(dto);
        }













    }
}


