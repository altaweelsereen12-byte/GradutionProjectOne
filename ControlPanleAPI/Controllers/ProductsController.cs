using GraduationProjectDomain.Dtos;
using GraduationProjectDomain.Entity;
using GraduationProjectInfastructure.Interface;
using GraduationProjectService.Services.ProductsServices;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ControlPanleAPI.Controllers
{
    [Route("api/[controller]/")]
    public class ProductsController : Controller
    {
        private readonly IProductsService _ProductsService;
        private readonly IRepository<Product> _ProductsRepository;
        private readonly IRepository<Option> _OptionRepository;
        private readonly IRepository<OptionValue> _OptionValueRepository;
        private readonly IRepository<SubProduct> _SubProductRepository;
        private readonly IRepository<MainProduct> _MainProductRepository;

        public ProductsController(IProductsService ProductsService,
            IRepository<Product> ProductsRepository,
            IRepository<Option> OptionRepository,
            IRepository<OptionValue> OptionValueRepository,
            IRepository<SubProduct> SubProductRepository,
            IRepository<MainProduct> MainProductRepository)
        {

            _ProductsService = ProductsService;
            _OptionRepository = OptionRepository;
            _ProductsRepository = ProductsRepository;
            _OptionValueRepository = OptionValueRepository;
            _SubProductRepository = SubProductRepository;
            _MainProductRepository = MainProductRepository;
        }




        [HttpPost]
        [Route("listProducts")]//name api
        public List<MainProductsDto> listProducts(MainProductsFilterDto dto)
        {
            return _ProductsService.MainProducts(dto);
        }



        //[HttpPost]
        //[Route("Create")]//name api
        //public async Task<IActionResult> Creat([FromBody] CreatMainProductsDto dto)
        //{
        //    var (success, message) = await _ProductsService.Creat(dto);
        //    return Ok(new { success = success, message = message });

        //}

        [HttpPost]
        [Route("search")]//name api
        public async Task<IActionResult> Search([FromQuery] ProductSearchDto dto)
        {
            var (products, total) = await _ProductsService.SearchProductsAsync(dto);

            var result = products.Select(p => new ProductResultItemDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                BasePrice = p.BasePrice,
                SubProduct = p.SubProduct.Id,
                SubProductResult = new SubProductrResultDto
                {
                    Id = p.SubProduct?.Id,
                    Name = p.SubProduct?.Name,
                    MainProduct = p.SubProduct?.MainProduct.Adapt<MainProductsDto>(),
                },
                Images = p.ProductImages.Adapt<List<ImageBase64Dto>>(),
                Variants = p.Variants.Select(v => new VariantDto
                {
                    Id = v.Id,
                    SKU = v.SKU,
                    Price = v.Price,
                    Quantity = v.Quantity
                }),
                OptionValueIds = p.ProductOptionValues.Select(pov => pov.OptionValueId)
            });

            return Ok(new SearchProductResultDto<ProductResultItemDto>
            {
                TotalCount = total,
                Page = dto.Page,
                PageSize = dto.PageSize,
                Items = result.ToList()
            });
        }
        [HttpPost]
        [Route("searchUser")]//name api
        public async Task<IActionResult> SearchUser([FromBody] ProductSearchDto dto)
        {
            var (products, total) = await _ProductsService.SearchProductsAsyncUser(dto);

            var result = products.Select(p => new ProductResultItemDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                BasePrice = p.BasePrice,
                SubProduct = p.SubProduct.Id,
                SubProductResult = new SubProductrResultDto
                {
                    Id = p.SubProduct?.Id,
                    Name = p.SubProduct?.Name,
                    MainProduct = p.SubProduct?.MainProduct.Adapt<MainProductsDto>(),
                },
                Images = p.ProductImages.Adapt<List<ImageBase64Dto>>(),
                Variants = p.Variants.Select(v => new VariantDto
                {
                    Id = v.Id,
                    SKU = v.SKU,
                    Price = v.Price,
                    Quantity = v.Quantity
                }),
                OptionValueIds = p.ProductOptionValues.Select(pov => pov.OptionValueId)
            });

            return Ok(new SearchProductResultDto<ProductResultItemDto>
            {
                TotalCount = total,
                Page = dto.Page,
                PageSize = dto.PageSize,
                Items = result.ToList()
            });
        }

        //[HttpPost]
        //[Route("Edit")]//name api
        //public async Task<IActionResult> Edit([FromBody] EditMainProductsDto dto)
        //{
        //    var (success, message) = await _ProductsService.Edit(dto);
        //    return Ok(new { success = success, message = message });

        //}

        [HttpGet]
        [Route("Delete/{id}")] // اسم الـ API
        public async Task<IActionResult> Delete(int id)
        {
            var (success, message) = await _ProductsService.Delete(id);
            return Ok(new { success = success, message = message });
        }



        [HttpPost]
        [Route("Create")]//name api
        public async Task<IActionResult> Create([FromForm] CreatMainProductsDto dto)
        {
            var (success, message) = await _ProductsService.Creat(dto);
            return Ok(new { success = success, message = message });

        }


        [HttpPost]
        [Route("Edit")]//name api
        public async Task<IActionResult> Edite([FromForm] EditMainProductsDto dto)
        {
            var (success, message) = await _ProductsService.Edit(dto);
            return Ok(new { success = success, message = message });

        }
        [Route("CreateProduct")]//name api

        public async Task<IActionResult> CreateProduct([FromForm] ProductCreateDto dto)
        {
            // Model validation handled by FluentValidation pipeline (registered)
            try
            {
                var product = await _ProductsService.CreateProductAsync(dto);
                return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, new { product.Id });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet]
        [Route("GetProduct/{id}")]//name api
        public async Task<IActionResult> GetProduct(int id)
        {
            var product = await _ProductsRepository.Query()
                .Where(p => p.Id == id)
                .Select(p => new ProductResultItemDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    BasePrice = p.BasePrice,
                    SubProduct = p.SubProduct.Id,
                    SubProductResult = p.Adapt<SubProductrResultDto>(),
                    Images = p.ProductImages.Adapt<List<ImageBase64Dto>>(),
                    Variants = p.Variants.Select(v => new VariantDto
                    {
                        Id = v.Id,
                        SKU = v.SKU,
                        Price = v.Price,
                        Barcode=v.Barcode,
                        Quantity = v.Quantity
                    }),
                    OptionValueIds = p.ProductOptionValues.Select(pov => pov.OptionValueId)
                }).FirstOrDefaultAsync();

            if (product == null) return NotFound();
            return Ok(product);
        }
        [HttpGet]
        [Route("GetProductUser/{id}")]//name api
        public async Task<IActionResult> GetProductUser(int id)
        {
            var product = await _ProductsRepository.Query()
                .Where(p => p.Id == id)
                .Select(p => new ProductResultItemDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    BasePrice = p.BasePrice,
                    SubProduct = p.SubProduct.Id,
                    SubProductResult = new SubProductrResultDto
                    {
                        Id=p.SubProduct.Id,
                        Name=p.SubProduct.Name,
                        MainProduct=new MainProductsDto
                        {
                            Id=p.SubProduct.MainProduct.Id,
                            Name=p.SubProduct.MainProduct.Name
                        }
                    },
                    Images = p.ProductImages.Adapt<List<ImageBase64Dto>>(),

                    Variants = p.Variants.Select(v => new VariantDto
                    {
                        Id = v.Id,
                        SKU = v.SKU,
                        Price = v.Price,
                        Barcode=v.Barcode,
                        Quantity = v.Quantity,
                        VariantOptions=v.VariantOptions.Select(x=>new VariantOptionDto
                        {
                            OptionValue=new OptionValueDto
                            {
                                Id=x.OptionValue.Id,
                                Value=x.OptionValue.Value,
                                Option=x.OptionValue.Option.Adapt<OptionDto>(),
                                OptionId=x.OptionValue.OptionId

                            },
                            VariantId=x.VariantId,
                            Id=x.Id,
                            OptionValueId=x.OptionValueId

                            
                            

                        }).ToList(),
                    }),
                    OptionValueIds = p.ProductOptionValues.Select(pov => pov.OptionValueId)
                }).FirstOrDefaultAsync();

            if (product == null) return NotFound();
            return Ok(product);
        }

        [HttpGet]
        [Route("option")]//name api
        public async Task<IActionResult> GetOption()
        {
            var option = _OptionRepository.Query().Select(x => new OptionDto
            {
                Id = x.Id,
                Name = x.Name,
                Values = x.Values.Adapt<List<OptionValueDto>>()
            });


            return Ok(option);
        }
        [HttpGet]
        [Route("mainProductList")]//name api
        public async Task<IActionResult> subProduct()
        {
            var option = _MainProductRepository.Query().Select(x => new MainProductsDto
            {
                Id = x.Id,
                Name = x.Name,
                Description=x.Description,
                ImageUrl= x.ImageUrl
            });


            return Ok(option);
        }
 
        [HttpGet]
        [Route("mainProductListForUser")]//name api
        public async Task<IActionResult> mainProductListForUser()
        {
            var option = _MainProductRepository.Query().Select(x => new MainProductsDto
            {
                Id = x.Id,
                Name = x.Name,
                Description=x.Description,
                ImageUrl = x.ImageUrl

            }).Take(3).ToList();


            return Ok(option);
        }
    
        [HttpGet]
        [Route("getSubProductListbyMain/{id}")]//name api
        public async Task<IActionResult> MainProductList(int id)
        {
            var option = _SubProductRepository.Query().Where(x=>x.MainProductId==id).Select(x => new MainProductsDto
            {
                Id = x.Id,
                Name = x.Name,
                Description=x.Description
            });


            return Ok(option);
        }
        [HttpGet]
        [Route("getsubProducts")]//name api
        public async Task<IActionResult> SubProducts()
        {
            var option = _SubProductRepository.Query().Select(x => new SubProductDto
            {
                Id = x.Id,
                Name = x.Name,
            });


            return Ok(option);
        }

        [HttpGet]
        [Route("optionValues")]//name api
        public async Task<IActionResult> optionValues()
        {
            var option = _OptionValueRepository.Query().Select(x => new OptionValueDto
            {
                Id = x.Id,
                OptionId = x.OptionId,
                Value = x.Value,
            });


            return Ok(option);
        }

        [Authorize]
        [HttpPost]
        [Route("UpdateProduct")]//name api

        public async Task<IActionResult> UpdateProduct([FromForm] ProductCreateDto dto)
        {


            if (dto.Id == null)
                return BadRequest("ProductId mismatch.");

            try
            {
                var updatedProduct = await _ProductsService.UpdateProductAsync(dto);
                return Ok(new { message = "Product updated successfully", ProductId = updatedProduct.Id });
            }
            catch (DbUpdateConcurrencyException)
            {
                return Conflict("The product was updated by another process.");
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("listsubProduct/{id}")]
        public async Task<ActionResult<List<SubProductDto>>> List(int? id=null)
        {
            var items = await _ProductsService.ListByMainProductAsync(id);

            var result = items.Select(x => new SubProductDto
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                MainProductId = x.MainProductId,
                ImageUrl=x.ImageUrl,
                MainProduct = x.MainProduct.Adapt<MainProductsDto>()

            });


            return Ok(result);
        }

        [HttpPost]
        [Route("addsubProduct")]//name api

        public async Task<IActionResult> AddsubProduct([FromForm] SubProductDto dto)
        {

            var entity = new SubProductDto
            {
                Name = dto.Name,
                Description = dto.Description,
                MainProductId = dto.MainProductId.Value,
                Image=dto.Image,
            };


            var (success, message) = await _ProductsService.AddsubpeoductAsync(entity);
            return Ok(new { success = success, message = message });
        }

        [HttpPut("editsubProduct")]
        public async Task<IActionResult> EditsubProduct([FromForm] SubProductDto dto)
        {
            var entity = new SubProductDto
            {
                Id = dto.Id.Value,
                Name = dto.Name,
                Description = dto.Description,
                MainProductId = dto.MainProductId.Value,
                Image = dto.Image,  
            };

            var (success, message) = await _ProductsService.EditsubproductAsync(entity);
            return Ok(new { success = success, message = message });
        }
        [HttpGet("deleteProduct/{id}")]
        public async Task<IActionResult> EditsubProduct(int? id)
        {
            var product = await _ProductsRepository.Query().Where(x => x.Id == id).FirstOrDefaultAsync();

            if (product != null)
            {
                product.IsDeleted = true;
                _ProductsRepository.Update(product);
                await _ProductsRepository.SaveAsync();
            }
            return Ok(new { success =true});
        }

    }




























}


