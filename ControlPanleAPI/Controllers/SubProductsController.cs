using GraduationProjectDomain.Dtos;
using GraduationProjectDomain.Entity;
using GraduationProjectService.Services;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ControlPanelAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SubProductsController : ControllerBase
    {
        private readonly ISubProductService _subProductService;

        public SubProductsController(ISubProductService subProductService)
        {
            _subProductService = subProductService;
        }

        [HttpGet("list/{mainProductId:int}")]
        public async Task<ActionResult<List<SubProductDto>>> List(int mainProductId) 
        {
            var items = await _subProductService.ListByMainProductAsync(mainProductId);

            var result = new List<SubProductDto>();
            foreach (var sp in items)
            {
                result.Add(new SubProductDto

                {
                    Id = sp.Id,
                    Name = sp.Name,
                    Description = sp.Description,
                    IsDeleted = sp.IsDeleted,
                    MainProductId = sp.MainProductId
                });
            }

            return Ok(result);
        }

        [HttpPost("add")]
        public async Task<IActionResult> Add([FromBody] SubProductDto dto)
        {
            var entity = new SubProduct
            {
                Name = dto.Name,
                Description = dto.Description,
                IsDeleted = dto.IsDeleted,
                MainProductId = dto.MainProductId
            };

            await _subProductService.AddAsync(entity);
            return Ok(new { message = "SubProduct added successfully" });
        }

        [HttpPut("edit")]
        public async Task<IActionResult> Edit([FromBody] SubProductDto dto)
        {
            var entity = new SubProduct
            {
                Id = dto.Id,
                Name = dto.Name,
                Description = dto.Description,
                IsDeleted = dto.IsDeleted,
                MainProductId = dto.MainProductId
            };

            await _subProductService.EditAsync(entity);
            return Ok(new { message = "SubProduct updated successfully" });
        }
    }
}