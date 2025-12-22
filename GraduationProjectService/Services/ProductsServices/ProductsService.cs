using GraduationProjectDomain.Dtos;
using GraduationProjectDomain.Entity;
using GraduationProjectInfastructure.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Buffers.Text;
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
        private readonly IRepository<SubProduct> _subProductRepository;
        private readonly IHttpContextAccessor _http;



        public ProductsService(IRepository<MainProduct> MainProductsRepository,
             IRepository<Admin> AdminRepository, IHttpContextAccessor http,
            IRepository<Product> ProductRepository , 
            IRepository<OptionValue> OptionValuesRepository,
            IRepository<ProductOptionValue> ProductOptionValueRepository,
            IRepository<ProductVariant> ProductVariantsRepository,
            IRepository<VariantOption> VariantOptionRepository,
            IRepository<ProductImage> ProductImagesRepository,
            IRepository<SubProduct> subProductRepository)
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
            _subProductRepository = subProductRepository;
        }



        #region Main Product

        public List<MainProductsDto> MainProducts(MainProductsFilterDto dto)
        {
            var q = _MainProductsRepository.Query().Where(x=>!x.IsDeleted);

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
                ImageUrl=a.ImageUrl
            }).ToList();

        }

        public async Task<(bool Success, string Message)> Creat(CreatMainProductsDto dto)
        {
            var adminId = _http.HttpContext?.User?
.FindFirstValue(ClaimTypes.NameIdentifier);


            var adminDetails = _AdminRepository.Query()
                .FirstOrDefault(d => d.Id == int.Parse(adminId));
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
            using var ms = new MemoryStream();
            await dto.Image.CopyToAsync(ms);
            var base64 = Convert.ToBase64String(ms.ToArray());

            MainProduct mp = new MainProduct() { Name = dto.Name, Description = dto.Description,
                ImageUrl= base64,
                CreatedDate = DateTime.Now, CreatedBy = adminDetails?.Username??"" };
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

            using var ms = new MemoryStream();
            await dto.Image.CopyToAsync(ms);
            var base64 = Convert.ToBase64String(ms.ToArray());

            mainProduct.Name=dto.Name;
            mainProduct.ImageUrl = base64;

            mainProduct.Description = dto.Description;
            _MainProductsRepository.Update(mainProduct);
            await _MainProductsRepository.SaveAsync();
            return (true, "Add Success");


        }

        public async Task<(bool Success, string Message)> Delete(int id)
        {
            // تحقق إذا المعرف موجود
            var mainProduct = _MainProductsRepository.Query().FirstOrDefault(a => a.Id == id);

            if (mainProduct == null)
            {
                return (false, "Product does not exist");
            }

            // الحذف المنطقي
            mainProduct.IsDeleted = true;

            _MainProductsRepository.Delete(mainProduct);
            await _MainProductsRepository.SaveAsync();

            return (true, "Product deleted successfully");
        }
        #endregion

        #region Product
        public async Task<(List<Product>, int)> SearchProductsAsync(ProductSearchDto dto)
        {
            var adminId = _http.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
                bool isSuperAdmin = false;

            var adminDetails = _AdminRepository.Query()
                .FirstOrDefault(d => d.Id == int.Parse(adminId));

            if (adminDetails != null)
            {
               
                if (adminDetails.RoleId == 1)
                {
                     isSuperAdmin=true;
                }

                else isSuperAdmin= false;
            }

          


            var query = _ProductRepository.Query().Where(x=>!x.IsDeleted)
                .Include(p => p.Variants)
                .Include(p => p.ProductOptionValues)
                .Include(p=>p.ProductImages)                             
                .Include(x => x.SubProduct).ThenInclude(x=>x.MainProduct)

                .AsQueryable();

            if (isSuperAdmin != false)
            {
                query = query.Where(i => i.AdminId == int.Parse(adminId));
            }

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
            if( dto.SubProduct.HasValue)
                query = query.Where(p => p.SubProductId == dto.SubProduct);
            if(dto.AdminId.HasValue)
                query = query.Where(p => p.AdminId >= dto.AdminId.Value);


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
        public async Task<(List<Product>, int)> SearchProductsAsyncUser(ProductSearchDto dto)
        {
          

            var query = _ProductRepository.Query()
                .Include(p => p.Variants)
                .Include(p => p.ProductOptionValues)
                .Include(p=>p.ProductImages)                             
                .Include(x => x.SubProduct).ThenInclude(x=>x.MainProduct)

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
            if( dto.SubProduct.HasValue)
                query = query.Where(p => p.SubProductId == dto.SubProduct);
            if(dto.AdminId.HasValue)
                query = query.Where(p => p.AdminId >= dto.AdminId.Value);


            // فلترة حسب خيارات (OptionValueIds)
            if (dto.OptionValueIds != null && dto.OptionValueIds.Any())
            {
                query = query.Where(p => dto.OptionValueIds.Any(id =>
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
        public string ConvertToBase64(IFormFile file)
        {
            using (var ms = new MemoryStream())
            {
                file.CopyTo(ms);
                byte[] fileBytes = ms.ToArray();
                return Convert.ToBase64String(fileBytes);
            }
        }
        public async Task<Product> CreateProductAsync(ProductCreateDto dto)
        {
            // Ownership check done by Validator for seller presence; but here we can load seller
            var adminId = _http.HttpContext?.User?
    .FindFirstValue(ClaimTypes.NameIdentifier);

            try
            {
                var product = new Product
                {
                    AdminId = int.Parse(adminId),
                    Name = dto.Name,
                    Description = dto.Description,
                    BasePrice = dto.BasePrice,
                    SubProductId=dto.SubProduct,
                };

                _ProductRepository.Add(product);
                await _ProductRepository.SaveAsync();
                if (dto.Images?.Any() == true)
                {
                    foreach (var img in dto.Images)
                    {
                        using var ms = new MemoryStream();
                        await img.CopyToAsync(ms);
                        var base64 = Convert.ToBase64String(ms.ToArray());

                        _ProductImagesRepository.Add(new ProductImage
                        {
                            ProductId = product.Id,
                            ImageUrl = base64,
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
        public async Task<Product> UpdateProductAsync( ProductCreateDto dto)
        {
            var product =  _ProductRepository.Query().FirstOrDefault(x=>x.Id==dto.Id);
            if (product == null) throw new Exception("Product not found");

            // Update basic info
            product.Name = dto.Name;
            product.Description = dto.Description;
            product.BasePrice = dto.BasePrice;
            product.SubProductId = dto.SubProduct;

            _ProductRepository.Update(product);
            await _ProductRepository.SaveAsync();

            // Update images
            if (dto.Images?.Any() == true)
            {
                // حذف الصور القديمة
                var oldImages = _ProductImagesRepository.Query()
                                    .Where(pi => pi.ProductId == product.Id)
                                    .ToList();
                _ProductImagesRepository.Delete(oldImages);
                await _ProductImagesRepository.SaveAsync();

                // إضافة الصور الجديدة
                foreach (var img in dto.Images)
                {
                    using var ms = new MemoryStream();
                    await img.CopyToAsync(ms);
                    var base64 = Convert.ToBase64String(ms.ToArray());

                    _ProductImagesRepository.Add(new ProductImage
                    {
                        ProductId = product.Id,
                        ImageUrl = base64,
                        CreatedAt = DateTime.Now
                    });
                }
                await _ProductImagesRepository.SaveAsync();
            }

            // Update product option values
            if (dto.OptionValueIds?.Any() == true)
            {
                var existingOptionValues = _OptionValuesRepository.Query()
                    .Where(v => dto.OptionValueIds.Contains(v.Id))
                    .Select(v => v.Id)
                    .ToList();

                var missing = dto.OptionValueIds.Except(existingOptionValues).ToList();
                if (missing.Any())
                    throw new Exception($"Some option values not found: {string.Join(',', missing)}");

                // حذف القديم وربط الجديد
                var oldOptions = _ProductOptionValueRepository.Query()
                                    .Where(pv => pv.ProductId == product.Id)
                                    .ToList();
                _ProductOptionValueRepository.Delete(oldOptions);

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

            // Update variants
            foreach (var v in dto.Variants)
            {
                ProductVariant variant = null;
                if (v.Id > 0)
                {
                    // تعديل Variant موجود
                    variant =  _ProductVariantsRepository.Query().FirstOrDefault(x => x.Id==v.Id.Value);
                    if (variant == null) throw new Exception($"Variant not found: {v.Id}");
                }
                else
                {
                    // إضافة Variant جديد
                    variant = new ProductVariant { ProductId = product.Id };
                    _ProductVariantsRepository.Add(variant);
                }

                // تحقق من SKU uniqueness
                if (!string.IsNullOrEmpty(v.SKU))
                {
                    var exists = await _ProductVariantsRepository
                        .Any(x => x.SKU == v.SKU && x.Id != variant.Id);
                    if (exists) throw new Exception($"SKU already exists: {v.SKU}");
                }

                variant.SKU = v.SKU;
                variant.Price = v.Price;
                variant.Quantity = v.Quantity;
                variant.Barcode = v.Barcode;
                variant.ImageUrl = v.ImageUrl;

                _ProductVariantsRepository.Update(variant);
                await _ProductVariantsRepository.SaveAsync();

                // Update variant options
                if (v.OptionValueIds?.Any() == true)
                {
                    var vals = _OptionValuesRepository.Query()
                                .Where(ov => v.OptionValueIds.Contains(ov.Id))
                                .Select(ov => ov.Id)
                                .ToList();
                    if (vals.Count != v.OptionValueIds.Length)
                        throw new Exception("Invalid option value id in variant");

                    // حذف القديم وربط الجديد
                    var oldVariantOptions = _VariantOptionRepository.Query()
                                                .Where(vo => vo.VariantId == variant.Id)
                                                .ToList();
                    _VariantOptionRepository.Delete(oldVariantOptions);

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


        // Example: decrement quantity when selling
        public async Task ReserveVariantAsync(int variantId, int qty)
        {
            var variant =  _ProductVariantsRepository.Query().FirstOrDefault(x=>x.Id==variantId) ?? throw new Exception("Variant not found");
            if (variant.Quantity < qty) throw new Exception("Insufficient stock");
            variant.Quantity -= qty;
            await _ProductVariantsRepository.SaveAsync();
        }

        #endregion

        #region Sub Product
        public async Task<List<SubProduct>> ListByMainProductAsync(int? mainProductId)
        {
            var query = _subProductRepository.Query().AsNoTracking()
                .Include(x=>x.MainProduct);
            if (mainProductId.HasValue)
            {
               var  result = query.Where(sp => sp.MainProductId == mainProductId).ToListAsync();
                return await result;
               
            }
            return await query.ToListAsync();
        }

        public async Task<(bool Success, string Message)> AddsubpeoductAsync(SubProductDto dto)
        {
            var adminId = _http.HttpContext?.User?
.FindFirstValue(ClaimTypes.NameIdentifier);


            var adminDetails = _AdminRepository.Query()
                .FirstOrDefault(d => d.Id == int.Parse(adminId));
            if (dto == null)
            {
                return (false, "please enter all the required data");
            }
            if (string.IsNullOrEmpty(dto.Name))
            {
                return (false, "please enter all the required data");
            }
            if (await _subProductRepository.Any(x => x.Name.Trim().Equals(dto.Name.Trim())))
            {
                return (false, "The Name already exist ");
            }

            using var ms = new MemoryStream();
            await dto.Image.CopyToAsync(ms);
            var base64 = Convert.ToBase64String(ms.ToArray());

          
            SubProduct mp = new SubProduct() { Name = dto.Name,
                Description = dto.Description,
                MainProductId=dto.MainProductId.Value,
                CreatedDate = DateTime.Now,
                ImageUrl = base64,  
                CreatedBy = adminDetails?.Username??"" };

            _subProductRepository.Add(mp);
            await _subProductRepository.SaveAsync();

            return (true, "Add Success");
        }

        public async Task<(bool Success, string Message)> EditsubproductAsync(SubProductDto dto)
        {
         
            if (dto == null)
            {
                return (false, "please enter all the required data");
            }
            if (string.IsNullOrEmpty(dto.Name))
            {
                return (false, "please enter all the required data");
            }
            if (await _MainProductsRepository.Any(x => x.Id != dto.Id && x.Name.Trim().Equals(dto.Name.Trim())))
            {
                return (false, "The Name already exist ");
            }
            var mainProduct = _subProductRepository.Query().FirstOrDefault(a => a.Id == dto.Id);
            if (mainProduct == null)
            {
                return (false, "proudct is not exist");
            }
            using var ms = new MemoryStream();
            await dto.Image.CopyToAsync(ms);
            var base64 = Convert.ToBase64String(ms.ToArray());

            mainProduct.ImageUrl= base64;       
            mainProduct.Name = dto.Name;
            mainProduct.Description = dto.Description;
            _subProductRepository.Update(mainProduct);
            await _subProductRepository.SaveAsync();
            return (true, "Add Success");


        }
            
        public async Task<(bool Success, string Message)> DeleteSubProduct(int id)
        {  // تحقق إذا المعرف موجود
            var mainProduct = _subProductRepository.Query().FirstOrDefault(a => a.Id == id);

            if (mainProduct == null)
            {
                return (false, "Product does not exist");
            }

            // الحذف المنطقي
            mainProduct.IsDeleted = true;

            _subProductRepository.Delete(mainProduct);
            await _subProductRepository.SaveAsync();

            return (true, "Product deleted successfully");
           
        }
        #endregion
    }
}

