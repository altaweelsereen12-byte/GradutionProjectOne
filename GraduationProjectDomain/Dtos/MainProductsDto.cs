using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProjectDomain.Dtos
{
    public class MainProductsFilterDto
    {

        public string? Name { get; set; }
    }
    public class MainProductsDto
    {

        public int Id { get; set; }

        public string? Name { get; set; }
        public string? ImageUrl { get; set; }

        public string? Description { get; set; }
    }


    public class CreatMainProductsDto
    {

        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? ImageUrl { get; set; }
        public IFormFile? Image { get; set; }

    }

    public class EditMainProductsDto
    {
        public int Id { get; set; }

        public string? Name { get; set; }
        public string? Description { get; set; }
        public IFormFile? Image { get; set; }

    }


}
