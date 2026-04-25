using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProjectDomain.Entity
{
    // =============================================
    // 📁 Models/  ← ضع الملف هنا في مشروع الـ API
    // =============================================


    // ── تعليق على المنتج ──────────────────────────
    public class ProductComment
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public int UserId { get; set; } 
        public string Content { get; set; } = null!;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public bool IsDeleted { get; set; } = false;

        // Navigation
        public Product? Product { get; set; }
        public User? User { get; set; }
        public ICollection<CommentReply> Replies { get; set; } = [];
        public ICollection<CommentReaction> Reactions { get; set; } = [];
    }

    // ── رد على تعليق ──────────────────────────────
    public class CommentReply
    {
        public int Id { get; set; }
        public int CommentId { get; set; }
        public int UserId { get; set; } 
        public string Content { get; set; } = null!;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool IsDeleted { get; set; } = false;

        // Navigation
        public User? User { get; set; }

        public ProductComment? Comment { get; set; }
    }

    // ── تفاعل (لايك / ديسلايك) ────────────────────
    public class CommentReaction
    {
        public int Id { get; set; }
        public int CommentId { get; set; }
        public int UserId { get; set; } 
        public bool IsLike { get; set; }   // true=Like, false=Dislike
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public User? User { get; set; }

        public ProductComment? Comment { get; set; }
    }

    // ── تقييم المنتج بالنجوم ──────────────────────
    public class ProductRating
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public int UserId { get; set; } 
        public byte Stars { get; set; }   // 1-5
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        // Navigation
        public User? User { get; set; }

        public Product? Product { get; set; }
    }
}
