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
        public List<MainProductsDto> listProducts(MainProductsFilterDto dto)
        {
            return _ProductsService.MainProducts(dto);
        }



        [HttpPost]
        [Route("Create")]//name api
        public async Task<IActionResult> Creat([FromBody] CreatMainProductsDto dto)
        {
            var (success, message) = await _ProductsService.Creat(dto);
            return Ok(new { success = success, message = message });

        }


        [HttpPost]
        [Route("Edit")]//name api
        public async Task<IActionResult> Edit([FromBody]EditMainProductsDto dto) {
            var (success, message) = await _ProductsService.Edit(dto);
            return Ok(new { success = success , message = message });

        }






    }
}


