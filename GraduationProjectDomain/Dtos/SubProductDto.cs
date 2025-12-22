using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProjectDomain.Dtos
{
    public class SubProductDto
    {
        public int ?Id { get; set; }
        public string ?Name { get; set; }
        public string? Description { get; set; }
        public int? MainProductId { get; set; }
        public IFormFile? Image { get; set; }
        public string? ImageUrl { get; set; }

        public MainProductsDto MainProduct { get; set; }
    }
}
