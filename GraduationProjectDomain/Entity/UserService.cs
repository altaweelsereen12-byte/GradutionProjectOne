using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProjectDomain.Entity
{// ============================================================
 // ServiceOffering.cs — الخدمة التي يقدمها المستخدم
 // ============================================================
    public class ServiceOffering
    {
        public int Id { get; set; }
        public int ProviderId { get; set; }              // المستخدم مقدّم الخدمة
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string Category { get; set; } = null!;   // صيانة، تنظيف، إلخ
        public decimal Price { get; set; }
        public string? ImageUrl { get; set; }
        public bool IsAvailable { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public virtual User Provider { get; set; } = null!;
        public virtual ICollection<ServiceRequest> Requests { get; set; } = new List<ServiceRequest>();
        public virtual ICollection<ServiceRating> ServiceRatings { get; set; } = new List<ServiceRating>();
    }


    public class ServiceComment
    {
        public int Id { get; set; }
        public int ServiceOfferingId { get; set; }
        public int UserId { get; set; }
        public string Content { get; set; } = null!;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // NULL means this is a top-level comment; non-null means it's a reply
        public int? ParentCommentId { get; set; }

        public virtual ServiceOffering ServiceOffering { get; set; } = null!;
        public virtual User User { get; set; } = null!;
        public virtual ServiceComment? ParentComment { get; set; }
        public virtual ICollection<ServiceComment> Replies { get; set; } = new List<ServiceComment>();
        public virtual ICollection<ServiceCommentReaction> Reactions { get; set; } = new List<ServiceCommentReaction>();

    }
    public class ServiceCommentReaction
    {
        public int Id { get; set; }
        public int ServiceCommentId { get; set; }
        public int UserId { get; set; }
        public bool IsLike { get; set; }          // true = Like, false = Dislike
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public virtual ServiceComment Comment { get; set; } = null!;
        public virtual User User { get; set; } = null!;
    }
    public class ServiceRating
    {
        public int Id { get; set; }
        public int ServiceOfferingId { get; set; }
        public int UserId { get; set; }
        public int Stars { get; set; }             // 1 – 5
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        public virtual ServiceOffering ServiceOffering { get; set; } = null!;
        public virtual User User { get; set; } = null!;
    }

    // ============================================================
    // ServiceRequest.cs — طلب خدمة (مثل OrderItem ولكن للخدمات)
    // ============================================================
    public class ServiceRequest
    {
        public int Id { get; set; }
        public int ServiceOfferingId { get; set; }
        public int RequesterId { get; set; }             // المستخدم الطالب
        public int OrderId { get; set; }                 // مربوط بالأوردر
        public string? Notes { get; set; }
        public string Status { get; set; } = "Pending";  // Pending / Accepted / Rejected
        public DateTime RequestedAt { get; set; } = DateTime.UtcNow;

        public virtual ServiceOffering ServiceOffering { get; set; } = null!;
        public virtual User Requester { get; set; } = null!;
        public virtual Order Order { get; set; } = null!;
    }
}
