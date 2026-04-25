using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProjectDomain.Dtos
{
   

    public record CreateCommentDto(
        int ProductId,
        string Content           // مطلوب، الجسم التعليق
    );

    public record UpdateCommentDto(
        string Content
    );

    public record CommentDto(
        int Id,
        int ProductId,
        int UserId,
        string ? UserName,
        string Content,
        DateTime CreatedAt,
        int LikesCount,
        int DislikesCount,
        bool? UserReaction,   // true=Like, false=Dislike, null=لا يوجد
        List<ReplyDto> Replies
    );

    // ─────────────── REPLIES ────────────────────

    public record CreateReplyDto(
        int CommentId,
        string Content
    );

    public record ReplyDto(
        int Id,
        int CommentId,
        int UserId,
        string UserName,
        string Content,
        DateTime CreatedAt
    );

    // ─────────────── REACTIONS ──────────────────

    public record ReactDto(
        int CommentId,
        bool IsLike       // true=Like ❤️ | false=Dislike 👎
    );

    // ─────────────── RATINGS ────────────────────

    public record UpsertRatingDto(
        int ProductId,
        byte Stars        // 1 to 5
    );

    public record RatingStatsDto(
        double AverageStars,    // متوسط التقييم
        int TotalRatings,    // عدد المقيّمين
        int UserStars        // تقييم المستخدم الحالي (0 إذا لم يقيّم)
    );
}
