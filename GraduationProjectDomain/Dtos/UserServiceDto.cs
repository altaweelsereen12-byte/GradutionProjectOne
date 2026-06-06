using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProjectDomain.Dtos
{
    // ============================================================
    // CreateServiceOfferingDto.cs — لإضافة خدمة جديدة
    // ============================================================
    public class CreateServiceOfferingDto
    {
        public string? Title { get; set; } = null!;
        public string? Description { get; set; } = null!;
        public string ?Category { get; set; } = null!;
        public decimal ?Price { get; set; }
        public string? ImageUrl { get; set; }
    }

    // ============================================================
    // ServiceOfferingResultDto.cs — لعرض الخدمة
    // ============================================================
    public class ServiceOfferingResultDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string Category { get; set; } = null!;
        public decimal Price { get; set; }
        public string? ImageUrl { get; set; }
        public bool IsAvailable { get; set; }
        public string ProviderName { get; set; } = null!;  // اسم مقدّم الخدمة
        public DateTime CreatedAt { get; set; }
    }

    // ============================================================
    // AddServiceToCartDto.cs — لإضافة خدمة للسلة
    // ============================================================
    public class AddServiceToCartDto
    {
        public int ServiceOfferingId { get; set; }
        public string? Notes { get; set; }
    }
    namespace GraduationProjectDomain.Dtos
    {
        // ─── Incoming ────────────────────────────────────────────────────

        public class AddServiceCommentDto
        {
            public string Content { get; set; } = null!;
        }

        public class AddServiceReplyDto
        {
            public string Content { get; set; } = null!;
        }

        public class ServiceReactDto
        {
            public bool IsLike { get; set; }
        }

        public class ServiceRatingDto
        {
            public int Stars { get; set; }   // 1-5
        }

        // ─── Outgoing ────────────────────────────────────────────────────

        public class ServiceReplyDto
        {
            public int Id { get; set; }
            public string UserId { get; set; } = null!;
            public string UserName { get; set; } = null!;
            public string Content { get; set; } = null!;
            public DateTime CreatedAt { get; set; }
        }

        public class ServiceCommentDto
        {
            public int Id { get; set; }
            public string UserId { get; set; } = null!;
            public string UserName { get; set; } = null!;
            public string Content { get; set; } = null!;
            public DateTime CreatedAt { get; set; }
            public int LikesCount { get; set; }
            public int DislikesCount { get; set; }
            public bool? UserReaction { get; set; }   // true=liked, false=disliked, null=none
            public List<ServiceReplyDto> Replies { get; set; } = new();
        }

        public class ServiceRatingStatsDto
        {
            public double AverageStars { get; set; }
            public int TotalRatings { get; set; }
            public int UserStars { get; set; }        // 0 = not rated yet
        }
    }
    // ── DTO ──────────────────────────────────────────────────────────────
    public class FeaturedServiceDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string Category { get; set; } = null!;
        public decimal Price { get; set; }
        public string? ImageUrl { get; set; }
        public string ProviderName { get; set; } = null!;
        public string ProviderInitials { get; set; } = null!;
        public double AverageRating { get; set; }
        public int ReviewCount { get; set; }
}

// ── Controller ───────────────────────────────────────────────────────

    }
