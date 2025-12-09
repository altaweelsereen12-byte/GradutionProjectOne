using GraduationProjectDomain.Dtos;
using GraduationProjectDomain.Entity;
using GraduationProjectInfastructure.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProjectService.Services.ProductsServices
{
    public class ProductsService : IProductsService
    {
        private readonly IRepository<MainProduct> _MainProductsRepository;
        private readonly IRepository<Admin> _AdminRepository;
        private readonly IRepository<Product> _ProductRepository;
        private readonly IRepository<OptionValue> _OptionValuesRepository;
        private readonly IRepository<ProductOptionValue> _ProductOptionValueRepository;
        private readonly IRepository<ProductVariant> _ProductVariantsRepository;
        private readonly IRepository<VariantOption> _VariantOptionRepository;
        private readonly IRepository<ProductImage> _ProductImagesRepository;
        private readonly IHttpContextAccessor _http;



        public ProductsService(IRepository<MainProduct> MainProductsRepository,
             IRepository<Admin> AdminRepository, IHttpContextAccessor http,
            IRepository<Product> ProductRepository , 
            IRepository<OptionValue> OptionValuesRepository,
            IRepository<ProductOptionValue> ProductOptionValueRepository,
            IRepository<ProductVariant> ProductVariantsRepository,
            IRepository<VariantOption> VariantOptionRepository,
            IRepository<ProductImage> ProductImagesRepository)
        {
            _MainProductsRepository = MainProductsRepository;
            _AdminRepository = AdminRepository;
            _http = http;
            _ProductRepository = ProductRepository;
            _OptionValuesRepository = OptionValuesRepository;  
            _ProductOptionValueRepository = ProductOptionValueRepository;
            _ProductVariantsRepository= ProductVariantsRepository; 
            _VariantOptionRepository = VariantOptionRepository;
            _ProductImagesRepository= ProductImagesRepository;  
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
        public async Task<(List<Product>, int)> SearchProductsAsync(ProductSearchDto dto)
        {
            var query = _ProductRepository.Query()
                .Include(p => p.Variants)
                .Include(p => p.ProductOptionValues)
                .Include(p=>p.ProductImages)
                .AsQueryable();

            // البحث بالاسم أو الوصف
            if (!string.IsNullOrWhiteSpace(dto.Query))
            {
                query = query.Where(p => p.Name.Contains(dto.Query) || p.Description.Contains(dto.Query));
            }

            // فلترة السعر (BasePrice)
            if (dto.MinPrice.HasValue)
                query = query.Where(p => p.BasePrice >= dto.MinPrice.Value);
            if (dto.MaxPrice.HasValue)
                query = query.Where(p => p.BasePrice <= dto.MaxPrice.Value);

            // فلترة حسب خيارات (OptionValueIds)
            if (dto.OptionValueIds != null && dto.OptionValueIds.Any())
            {
                query = query.Where(p => dto.OptionValueIds.All(id =>
                    p.ProductOptionValues.Any(pov => pov.OptionValueId == id)));
            }

            // الترتيب
            query = dto.SortBy switch
            {
                "priceAsc" => query.OrderBy(p => p.BasePrice),
                "priceDesc" => query.OrderByDescending(p => p.BasePrice),
                _ => query.OrderByDescending(p => p.CreatedAt) // الافتراضي: الأكثر شعبية / جديد
            };

            var totalCount = await query.CountAsync();

            // Pagination
            var skip = (dto.Page - 1) * dto.PageSize;
            var products = await query.Skip(skip).Take(dto.PageSize).ToListAsync();

            return (products, totalCount);
        }

        public async Task<Product> CreateProductAsync(ProductCreateDto dto)
        {
            // Ownership check done by Validator for seller presence; but here we can load seller
            var adminId = _http.HttpContext?.User?
            .FindFirstValue(JwtRegisteredClaimNames.Sub);

            try
            {
                var product = new Product
                {
                    AdminId = int.Parse(adminId),
                    Name = dto.Name,
                    Description = dto.Description,
                    BasePrice = dto.BasePrice
                };

                _ProductRepository.Add(product);
                await _ProductRepository.SaveAsync();
                if (dto.Images?.Any() == true)
                {
                    foreach (var img in dto.Images)
                    {
                        _ProductImagesRepository.Add(new ProductImage
                        {
                            ProductId = product.Id,
                            ImageUrl = img.ImageUrl,
                            CreatedAt = DateTime.Now
                        });
                    }
                    await _ProductImagesRepository.SaveAsync();
                }

                // link product option values (ensure they exist)
                if (dto.OptionValueIds?.Any() == true)
                {
                    var existingOptionValues =  _OptionValuesRepository.Query()
                        .Where(v => dto.OptionValueIds.Contains(v.Id))
                        .Select(v => v.Id)
                        .ToList();

                    var missing = dto.OptionValueIds.Except(existingOptionValues).ToList();
                    if (missing.Any())
                        throw new Exception($"Some option values not found: {string.Join(',', missing)}");

                    foreach (var valId in existingOptionValues)
                    {
                        _ProductOptionValueRepository.Add(new ProductOptionValue
                        {
                            ProductId = product.Id,
                            OptionValueId = valId
                        });
                    }
                    await _ProductOptionValueRepository.SaveAsync();
                }

                // Create variants
                foreach (var v in dto.Variants)
                {
                    // check SKU uniqueness before insert
                    if (!string.IsNullOrEmpty(v.SKU))
                    {
                        var exists = await _ProductVariantsRepository.Any(x => x.SKU == v.SKU);
                        if (exists) throw new Exception($"SKU already exists: {v.SKU}");
                    }

                    var variant = new ProductVariant
                    {
                        ProductId = product.Id,
                        SKU = v.SKU,
                        Price = v.Price,
                        Quantity = v.Quantity,
                        Barcode = v.Barcode,
                        ImageUrl = v.ImageUrl
                    };
                    _ProductVariantsRepository.Add(variant);
                    await _ProductVariantsRepository.SaveAsync(); // need variant id

                    // attach variant options
                    if (v.OptionValueIds?.Any() == true)
                    {
                        var vals =  _OptionValuesRepository.Query()
                            .Where(ov => v.OptionValueIds.Contains(ov.Id)).Select(ov => ov.Id).ToList();
                        if (vals.Count != v.OptionValueIds.Length)
                            throw new Exception("Invalid option value id in variant");

                        foreach (var valId in vals)
                        {
                            _VariantOptionRepository.Add(new VariantOption
                            {
                                VariantId = variant.Id,
                                OptionValueId = valId
                            });
                        }
                        await _VariantOptionRepository.SaveAsync();
                    }
                }

                return product;
            }
            catch
            {
                throw;
            }
        }
        public async Task<Product> UpdateProductAsync(ProductUpdateDto dto)
        {
            // جلب المنتج مع المتغيرات والخيارات
            var product = await _ProductRepository.Query()
                .Include(p => p.Variants).ThenInclude(v => v.VariantOptions)
                .Include(p => p.ProductOptionValues)
                .FirstOrDefaultAsync(p => p.Id == dto.Id);

            if (product == null)
                throw new Exception("Product not found.");


            // Concurrency check
            
            try
            {
                // تحديث الخصائص الأساسية
                product.Name = dto.Name;
                product.Description = dto.Description;
                product.BasePrice = dto.BasePrice;

                // تحديث ProductOptionValues



                _ProductOptionValueRepository.Delete(product.ProductOptionValues);
                if (dto.OptionValueIds?.Any() == true)
                {
                    foreach (var valId in dto.OptionValueIds)
                    {
                        _ProductOptionValueRepository.Add(new ProductOptionValue
                        {
                            ProductId = product.Id,
                            OptionValueId = valId
                        });
                    }
                }

                // تحديث Variants
                foreach (var variantDto in dto.Variants)
                {
                    var variant = product.Variants.FirstOrDefault(v => v.Id == variantDto.Id);
                    if (variant == null)
                    {
                        // إضافة Variant جديد
                        variant = new ProductVariant
                        {
                            ProductId = product.Id,
                            SKU = variantDto.SKU,
                            Price = variantDto.Price,
                            Quantity = variantDto.Quantity
                        };
                        _ProductVariantsRepository.Add(variant);
                        await _ProductVariantsRepository.SaveAsync();
                    }
                    else
                    {
                        // تعديل Variant موجود
                        variant.SKU = variantDto.SKU;
                        variant.Price = variantDto.Price;
                        variant.Quantity = variantDto.Quantity;
                    }

                    // تعديل VariantOptions
                    
                    _VariantOptionRepository.Delete(variant.VariantOptions);
                    if (variantDto.OptionValueIds?.Any() == true)
                    {
                        foreach (var valId in variantDto.OptionValueIds)
                        {
                            _VariantOptionRepository.Add(new VariantOption
                            {
                                VariantId = variant.Id,
                                OptionValueId = valId
                            });
                        }
                    }
                }

                await _ProductRepository.SaveAsync();
                await _VariantOptionRepository.SaveAsync();

                return product;
            }
            catch
            {
                throw;
            }
        }


        // Example: decrement quantity when selling
        public async Task ReserveVariantAsync(int variantId, int qty)
        {
            var variant =  _ProductVariantsRepository.Query().FirstOrDefault(x=>x.Id==variantId) ?? throw new Exception("Variant not found");
            if (variant.Quantity < qty) throw new Exception("Insufficient stock");
            variant.Quantity -= qty;
            await _ProductVariantsRepository.SaveAsync();
        }
    }
}

