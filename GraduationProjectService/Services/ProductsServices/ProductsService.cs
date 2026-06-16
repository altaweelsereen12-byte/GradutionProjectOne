using GraduationProjectDomain.Dtos;
using GraduationProjectDomain.Entity;
using GraduationProjectInfastructure.Interface;
using Mapster;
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
        private readonly IUnitOfWork _unitOfWork;


        public ProductsService(IRepository<MainProduct> MainProductsRepository,
             IRepository<Admin> AdminRepository, IHttpContextAccessor http,
            IRepository<Product> ProductRepository , 
            IRepository<OptionValue> OptionValuesRepository,
            IRepository<ProductOptionValue> ProductOptionValueRepository,
            IRepository<ProductVariant> ProductVariantsRepository,
            IRepository<VariantOption> VariantOptionRepository,
            IRepository<ProductImage> ProductImagesRepository,
            IRepository<SubProduct> subProductRepository,
            IUnitOfWork unitOfWork)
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
            _unitOfWork = unitOfWork;   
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
            await _unitOfWork.SaveChangesAsync();

            //await _MainProductsRepository.SaveAsync();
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
            await _unitOfWork.SaveChangesAsync();

            //  await _MainProductsRepository.SaveAsync();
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

            _MainProductsRepository.Update(mainProduct);
            //   await _MainProductsRepository.SaveAsync();
           await  _unitOfWork.SaveChangesAsync(); 
            return (true, "Product deleted successfully");
        }
        #endregion

        #region Product
        public async Task<(List<ProductResultItemDto>, int)> SearchProductsAsync(ProductSearchDto dto)
        {
            var adminIdStr = _http.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(adminIdStr)) throw new Exception("Unauthorized");
            var adminId = int.Parse(adminIdStr);

            var adminDetails = await _AdminRepository.Query()
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.Id == adminId);

            bool isSuperAdmin = adminDetails?.RoleId == 1;

            // قاعدة query أساسية بدون Include
            var query = _ProductRepository.Query(tracking: false).AsNoTracking()
                .Where(p => !p.IsDeleted &&
                            !p.SubProduct.IsDeleted &&
                            !p.SubProduct.MainProduct.IsDeleted);

            // فلترة على AdminId إذا ليس super admin
            if (!isSuperAdmin)
                query = query.Where(p => p.AdminId == adminId);

            // البحث بالاسم أو الوصف
            if (!string.IsNullOrWhiteSpace(dto.Query))
                query = query.Where(p => p.Name.Contains(dto.Query) || p.Description.Contains(dto.Query));

            // فلترة السعر
            if (dto.MinPrice.HasValue)
                query = query.Where(p => p.BasePrice >= dto.MinPrice.Value);
            if (dto.MaxPrice.HasValue)
                query = query.Where(p => p.BasePrice <= dto.MaxPrice.Value);

            // فلترة SubProduct و AdminId
            if (dto.SubProduct.HasValue)
                query = query.Where(p => p.SubProductId == dto.SubProduct.Value);
            if (dto.AdminId.HasValue)
                query = query.Where(p => p.AdminId == dto.AdminId.Value);

            // فلترة OptionValues محسّنة
            if (dto.OptionValueIds?.Any() == true)
            {
                var optionIds = dto.OptionValueIds;
                query = query
                    .Where(p => p.ProductOptionValues
                        .Count(pov => optionIds.Contains(pov.OptionValueId)) == optionIds.Count());
            }

            // الترتيب
            query = dto.SortBy switch
            {
                "priceAsc" => query.OrderBy(p => p.BasePrice),
                "priceDesc" => query.OrderByDescending(p => p.BasePrice),
                _ => query.OrderByDescending(p => p.CreatedAt)
            };

            // احسب العدد الكلي قبل Pagination
            var totalCount = await query.CountAsync();

            // Pagination
            var skip = (dto.Page - 1) * dto.PageSize;
            var productIdsPage = await query
                .Select(p => p.Id)
                .Skip(skip)
                .Take(dto.PageSize)
                .ToListAsync();

            // جلب البيانات مع Include فقط للصفحة الحالية
            var productsPage = await _ProductRepository.Query().AsNoTracking()
                .Where(p => productIdsPage.Contains(p.Id))
                .Include(p => p.Variants)
                .Include(p => p.ProductOptionValues)
                .Include(p => p.ProductImages)
                .Include(p => p.SubProduct).ThenInclude(s => s.MainProduct)
                .ToListAsync();

            // Projection للـ DTO
            var result = productsPage.Select(p => new ProductResultItemDto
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
            }).ToList();

            return (result, totalCount);
        }

        public async Task<(List<Product>, int)> SearchProductsAsyncUser(ProductSearchDto dto)
        {
          

            var query = _ProductRepository.Query().Where(x=>!x.IsDeleted && !x.SubProduct.IsDeleted
            && !x.SubProduct.MainProduct.IsDeleted)
                .Include(p => p.Variants)
                .Include(p => p.ProductOptionValues)
                .Include(p=>p.ProductImages)                             
                .Include(x => x.SubProduct).ThenInclude(x=>x.MainProduct)

                .AsQueryable();

            if (dto != null)
            {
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
                if (dto.SubProduct.HasValue && dto.SubProduct>0)
                    query = query.Where(p => p.SubProductId == dto.SubProduct);
                if (dto.AdminId.HasValue)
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
            }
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
            var adminId = _http.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            if (adminId == null)
                throw new Exception("Unauthorized");

            // 1️⃣ إنشاء المنتج
            var product = new Product
            {
                AdminId = int.Parse(adminId),
                Name = dto.Name,
                Description = dto.Description,
                BasePrice = dto.BasePrice,
                SubProductId = dto.SubProduct
            };

            _ProductRepository.Add(product);

            // 2️⃣ الصور
            if (dto.Images?.Any() == true)
            {
                foreach (var img in dto.Images)
                {
                    using var ms = new MemoryStream();
                    await img.CopyToAsync(ms);
                    var base64 = Convert.ToBase64String(ms.ToArray());

                    _ProductImagesRepository.Add(new ProductImage
                    {
                        Product = product, // 🔥 ربط مباشر
                        ImageUrl = base64,
                        CreatedAt = DateTime.Now
                    });
                }
            }

            // 3️⃣ ربط ProductOptionValues
            if (dto.OptionValueIds?.Any() == true)
            {
                var existingOptionValues = _OptionValuesRepository.Query()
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
                        Product = product, // 🔥 ربط مباشر
                        OptionValueId = valId
                    });
                }
            }

            // 4️⃣ إنشاء Variants و VariantOptions
            if (dto.Variants?.Any() == true)
            {
                foreach (var v in dto.Variants)
                {
                    if (!string.IsNullOrEmpty(v.SKU))
                    {
                        var exists = await _ProductVariantsRepository.Any(x => x.SKU == v.SKU);
                        if (exists) throw new Exception($"SKU already exists: {v.SKU}");
                    }

                    var variant = new ProductVariant
                    {
                        Product = product, // 🔥 ربط مباشر
                        SKU = v.SKU,
                        Price = v.Price,
                        Quantity = v.Quantity,
                        Barcode = v.Barcode,
                        ImageUrl = v.ImageUrl
                    };
                    _ProductVariantsRepository.Add(variant);

                    if (v.OptionValueIds?.Any() == true)
                    {
                        var vals = _OptionValuesRepository.Query()
                            .Where(ov => v.OptionValueIds.Contains(ov.Id))
                            .Select(ov => ov.Id)
                            .ToList();

                        if (vals.Count != v.OptionValueIds.Length)
                            throw new Exception("Invalid option value id in variant");

                        foreach (var valId in vals)
                        {
                            _VariantOptionRepository.Add(new VariantOption
                            {
                                Variant = variant, // 🔥 ربط مباشر
                                OptionValueId = valId
                            });
                        }
                    }
                }
            }

            // 5️⃣ الحفظ مرة واحدة عبر UnitOfWork
            await _unitOfWork.SaveChangesAsync();

            return product;
        }

        public async Task<Product> UpdateProductAsync(ProductCreateDto dto)
        {
            var product = await _ProductRepository.Query(true)
                .FirstOrDefaultAsync(x => x.Id == dto.Id);

            if (product == null)
                throw new Exception("Product not found");

            // 1️⃣ تحديث البيانات الأساسية
            product.Name = dto.Name;
            product.Description = dto.Description;
            product.BasePrice = dto.BasePrice;
            product.SubProductId = dto.SubProduct;

            _ProductRepository.Update(product);

            // 2️⃣ تحديث الصور
            if (dto.Images?.Any() == true)
            {
                var oldImages = _ProductImagesRepository.Query()
                    .Where(pi => pi.ProductId == product.Id)
                    .ToList();

                _ProductImagesRepository.Delete(oldImages);

                foreach (var img in dto.Images)
                {
                    using var ms = new MemoryStream();
                    await img.CopyToAsync(ms);

                    _ProductImagesRepository.Add(new ProductImage
                    {
                        Product = product,
                        ImageUrl = Convert.ToBase64String(ms.ToArray()),
                        CreatedAt = DateTime.Now
                    });
                }
            }

            // 3️⃣ تحديث ProductOptionValues
            if (dto.OptionValueIds?.Any() == true)
            {
                var existingOptionValues = _OptionValuesRepository.Query()
                    .Where(v => dto.OptionValueIds.Contains(v.Id))
                    .Select(v => v.Id)
                    .ToList();

                var missing = dto.OptionValueIds.Except(existingOptionValues).ToList();
                if (missing.Any())
                    throw new Exception($"Some option values not found: {string.Join(',', missing)}");

                var oldOptions = _ProductOptionValueRepository.Query()
                    .Where(pv => pv.ProductId == product.Id)
                    .ToList();

                _ProductOptionValueRepository.Delete(oldOptions);

                foreach (var valId in existingOptionValues)
                {
                    _ProductOptionValueRepository.Add(new ProductOptionValue
                    {
                        Product = product,
                        OptionValueId = valId
                    });
                }
            }

            // 4️⃣ تحديث Variants و VariantOptions
            if (dto.Variants?.Any() == true)
            {
                foreach (var v in dto.Variants)
                {
                    ProductVariant variant = null;
                    bool isNew = false;

                    if (v.Id.HasValue && v.Id > 0)
                    {
                        variant = await _ProductVariantsRepository.Query(true)
                            .FirstOrDefaultAsync(x => x.Id == v.Id.Value);

                        if (variant == null)
                            throw new Exception($"Variant not found: {v.Id}");
                    }
                    else
                    {
                        variant = new ProductVariant
                        {
                            Product = product
                        };
                        isNew = true;
                    }

                    // تحقق من SKU uniqueness
                    if (!string.IsNullOrEmpty(v.SKU))
                    {
                        var exists = await _ProductVariantsRepository
                            .Any(x => x.SKU == v.SKU && x.Id != variant.Id);

                        if (exists)
                            throw new Exception($"SKU already exists: {v.SKU}");
                    }

                    variant.SKU = v.SKU;
                    variant.Price = v.Price;
                    variant.Quantity = v.Quantity;
                    variant.Barcode = v.Barcode;
                    variant.ImageUrl = v.ImageUrl;

                    // ✅ Add or Update based on whether the variant is new
                    if (isNew)
                        _ProductVariantsRepository.Add(variant);
                    else
                        _ProductVariantsRepository.Update(variant);

                    // تحديث VariantOptions
                    if (v.OptionValueIds?.Any() == true)
                    {
                        var vals = _OptionValuesRepository.Query()
                            .Where(ov => v.OptionValueIds.Contains(ov.Id))
                            .Select(ov => ov.Id)
                            .ToList();

                        if (vals.Count != v.OptionValueIds.Length)
                            throw new Exception("Invalid option value id in variant");

                        // ✅ Only delete old VariantOptions if the variant already exists in DB
                        if (!isNew)
                        {
                            var oldVariantOptions = _VariantOptionRepository.Query()
                                .Where(vo => vo.VariantId == variant.Id)
                                .ToList();

                            _VariantOptionRepository.Delete(oldVariantOptions);
                        }

                        foreach (var valId in vals)
                        {
                            _VariantOptionRepository.Add(new VariantOption
                            {
                                Variant = variant,
                                OptionValueId = valId
                            });
                        }
                    }
                }
            }

            // 5️⃣ الحفظ مرة واحدة عبر UnitOfWork
            await _unitOfWork.SaveChangesAsync();

            return product;
        }


        // Example: decrement quantity when selling
        public async Task ReserveVariantAsync(int variantId, int qty)
        {
            var variant =  _ProductVariantsRepository.Query().FirstOrDefault(x=>x.Id==variantId) ?? throw new Exception("Variant not found");
            if (variant.Quantity < qty) throw new Exception("Insufficient stock");
            variant.Quantity -= qty;

            await _unitOfWork.SaveChangesAsync();

            //  await _ProductVariantsRepository.SaveAsync();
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
            if (await _subProductRepository.Any(x => x.Name.Trim().Equals(dto.Name.Trim()) && x.MainProductId==dto.MainProductId ))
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
            //  await _subProductRepository.SaveAsync();
            await _unitOfWork.SaveChangesAsync();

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
            //  await _subProductRepository.SaveAsync();
            await _unitOfWork.SaveChangesAsync();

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
            //  await _subProductRepository.SaveAsync();
            await _unitOfWork.SaveChangesAsync();

            return (true, "Product deleted successfully");
           
        }
        #endregion
    }
}

