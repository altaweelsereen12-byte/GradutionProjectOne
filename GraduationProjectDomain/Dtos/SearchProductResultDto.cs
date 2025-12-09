using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProjectDomain.Dtos
{
    public class SearchProductResultDto<T>
    {
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public List<T> Items { get; set; }
    }
    public class ProductResultItemDto
    {
        public int ?Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal BasePrice { get; set; }
        public SubProductrResultDto SubProductResult { get; set; }
        public int SubProduct { get; set; }
        public IEnumerable<VariantDto> Variants { get; set; }
        public IEnumerable<int> OptionValueIds { get; set; }
        public List<ImageBase64Dto> Images { get; init; } = new(); // صور المنتج

    }

    public class SubProductrResultDto
    {
       public int? Id {get; set; }   
        public string Name { get; set; }    
        public MainProductsDto MainProduct { get; set; }    

    }

}
