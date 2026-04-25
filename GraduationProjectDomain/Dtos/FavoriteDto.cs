using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProjectDomain.Dtos
{
    // DTOs/FavoriteDto.cs

    public class FavoriteProductDto
    {
        public int ProductId { get; set; }
        public string Name { get; set; } = null!;
        public decimal BasePrice { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<ImageBase64Dto> Images { get; set; } = new();
        public SubProductDto? SubProductResult { get; set; }
    }

    public class ToggleFavoriteDto
    {
        public int ProductId { get; set; }
    }

    public class FavoriteResultDto
    {
        public bool IsFavorite { get; set; }
        public string Message { get; set; } = null!;
    }
}
