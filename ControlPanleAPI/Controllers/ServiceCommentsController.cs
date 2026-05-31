using GraduationProjectDomain.Dtos;
using GraduationProjectDomain.Dtos.GraduationProjectDomain.Dtos;
using GraduationProjectDomain.Entity;
using GraduationProjectInfastructure.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

/// <summary>
/// Handles comments, replies, reactions, and ratings for ServiceOffering.
///
/// Routes:
///   GET    api/service-comments/{serviceId}/comments          → list comments + replies
///   POST   api/service-comments/{serviceId}/comments          → add comment   [Auth]
///   DELETE api/service-comments/comments/{id}                 → delete own comment [Auth]
///   POST   api/service-comments/comments/{commentId}/replies  → add reply     [Auth]
///   POST   api/service-comments/comments/{commentId}/react    → like/dislike  [Auth]
///   GET    api/service-comments/{serviceId}/ratings           → rating stats
///   POST   api/service-comments/{serviceId}/ratings           → submit/update rating [Auth]
/// </summary>
[ApiController]
[Route("api/service-comments")]
public class ServiceCommentsController : ControllerBase
{
    private readonly IRepository<ServiceComment> _commentRepo;
    private readonly IRepository<ServiceCommentReaction> _reactionRepo;
    private readonly IRepository<ServiceRating> _ratingRepo;
    private readonly IRepository<ServiceOffering> _serviceRepo;
    private readonly IUnitOfWork _unitOfWork;

    public ServiceCommentsController(
        IRepository<ServiceComment> commentRepo,
        IRepository<ServiceCommentReaction> reactionRepo,
        IRepository<ServiceRating> ratingRepo,
        IRepository<ServiceOffering> serviceRepo,
        IUnitOfWork unitOfWork)
    {
        _commentRepo = commentRepo;
        _reactionRepo = reactionRepo;
        _ratingRepo = ratingRepo;
        _serviceRepo = serviceRepo;
        _unitOfWork = unitOfWork;
    }

    // ─────────────────────────────────────────────────────────────
    // GET api/service-comments/{serviceId}/comments
    // Returns top-level comments with nested replies and reactions
    // ─────────────────────────────────────────────────────────────
    [HttpGet("{serviceId}/comments")]
    public async Task<IActionResult> GetComments(int serviceId)
    {
        // Resolve current user (may be null for guests)
        int? currentUserId = null;
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (claim != null) currentUserId = int.Parse(claim);

        var comments = await _commentRepo.Query()
            .Where(c => c.ServiceOfferingId == serviceId && c.ParentCommentId == null)
            .Include(c => c.User)
            .Include(c => c.Reactions)
            .Include(c => c.Replies).ThenInclude(r => r.User)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();

        var result = comments.Select(c => MapComment(c, currentUserId));
        return Ok(result);
    }

    // ─────────────────────────────────────────────────────────────
    // POST api/service-comments/{serviceId}/comments
    // ─────────────────────────────────────────────────────────────
    [Authorize]
    [HttpPost("{serviceId}/comments")]
    public async Task<IActionResult> AddComment(int serviceId, [FromBody] AddServiceCommentDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Content))
            return BadRequest(new { message = "Comment cannot be empty" });

        // Verify service exists
        var serviceExists = await _serviceRepo.Query().AnyAsync(s => s.Id == serviceId);
        if (!serviceExists)
            return NotFound(new { message = "Service not found" });

        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        _commentRepo.Add(new ServiceComment
        {
            ServiceOfferingId = serviceId,
            UserId = userId,
            Content = dto.Content.Trim(),
            ParentCommentId = null,
            CreatedAt = DateTime.UtcNow
        });

        await _unitOfWork.SaveChangesAsync();
        return Ok(new { message = "Comment added" });
    }

    // ─────────────────────────────────────────────────────────────
    // DELETE api/service-comments/comments/{id}
    // ─────────────────────────────────────────────────────────────
    [Authorize]
    [HttpDelete("comments/{id}")]
    public async Task<IActionResult> DeleteComment(int id)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var comment = await _commentRepo.Query()
            .FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);

        if (comment == null)
            return NotFound(new { message = "Comment not found or not yours" });

        _commentRepo.Delete(comment);
        await _unitOfWork.SaveChangesAsync();
        return NoContent();
    }

    // ─────────────────────────────────────────────────────────────
    // POST api/service-comments/comments/{commentId}/replies
    // ─────────────────────────────────────────────────────────────
    [Authorize]
    [HttpPost("comments/{commentId}/replies")]
    public async Task<IActionResult> AddReply(int commentId, [FromBody] AddServiceReplyDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Content))
            return BadRequest(new { message = "Reply cannot be empty" });

        var parent = await _commentRepo.Query()
            .FirstOrDefaultAsync(c => c.Id == commentId && c.ParentCommentId == null);

        if (parent == null)
            return NotFound(new { message = "Comment not found" });

        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        _commentRepo.Add(new ServiceComment
        {
            ServiceOfferingId = parent.ServiceOfferingId,
            UserId = userId,
            Content = dto.Content.Trim(),
            ParentCommentId = commentId,
            CreatedAt = DateTime.UtcNow
        });

        await _unitOfWork.SaveChangesAsync();
        return Ok(new { message = "Reply added" });
    }

    // ─────────────────────────────────────────────────────────────
    // POST api/service-comments/comments/{commentId}/react
    // Body: { "isLike": true/false }
    // Calling with same value toggles it off (removes reaction)
    // ─────────────────────────────────────────────────────────────
    [Authorize]
    [HttpPost("comments/{commentId}/react")]
    public async Task<IActionResult> React(int commentId, [FromBody] ServiceReactDto dto)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var existing = await _reactionRepo.Query()
            .FirstOrDefaultAsync(r => r.ServiceCommentId == commentId && r.UserId == userId);

        if (existing != null)
        {
            if (existing.IsLike == dto.IsLike)
            {
                // Same reaction → toggle off
                _reactionRepo.Delete(existing);
            }
            else
            {
                // Switch reaction
                existing.IsLike = dto.IsLike;
            }
        }
        else
        {
            _reactionRepo.Add(new ServiceCommentReaction
            {
                ServiceCommentId = commentId,
                UserId = userId,
                IsLike = dto.IsLike,
                CreatedAt = DateTime.UtcNow
            });
        }

        await _unitOfWork.SaveChangesAsync();
        return Ok(new { message = "Reaction updated" });
    }

    // ─────────────────────────────────────────────────────────────
    // GET api/service-comments/{serviceId}/ratings
    // ─────────────────────────────────────────────────────────────
    [HttpGet("{serviceId}/ratings")]
    public async Task<IActionResult> GetRatingStats(int serviceId)
    {
        int? currentUserId = null;
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (claim != null) currentUserId = int.Parse(claim);

        var ratings = await _ratingRepo.Query()
            .Where(r => r.ServiceOfferingId == serviceId)
            .ToListAsync();

        var userRating = currentUserId.HasValue
            ? ratings.FirstOrDefault(r => r.UserId == currentUserId.Value)
            : null;

        return Ok(new ServiceRatingStatsDto
        {
            AverageStars = ratings.Any() ? Math.Round(ratings.Average(r => r.Stars), 1) : 0,
            TotalRatings = ratings.Count,
            UserStars = userRating?.Stars ?? 0
        });
    }

    // ─────────────────────────────────────────────────────────────
    // POST api/service-comments/{serviceId}/ratings
    // Upsert: inserts or updates the user's rating
    // ─────────────────────────────────────────────────────────────
    [Authorize]
    [HttpPost("{serviceId}/ratings")]
    public async Task<IActionResult> SubmitRating(int serviceId, [FromBody] ServiceRatingDto dto)
    {
        if (dto.Stars < 1 || dto.Stars > 5)
            return BadRequest(new { message = "Stars must be between 1 and 5" });

        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var existing = await _ratingRepo.Query()
            .FirstOrDefaultAsync(r => r.ServiceOfferingId == serviceId && r.UserId == userId);

        if (existing != null)
        {
            existing.Stars = (byte)dto.Stars;
            existing.UpdatedAt = DateTime.UtcNow;
        }
        else
        {
            _ratingRepo.Add(new ServiceRating
            {
                ServiceOfferingId = serviceId,
                UserId = userId,
                Stars = (byte)dto.Stars,
                CreatedAt = DateTime.UtcNow
            });
        }

        await _unitOfWork.SaveChangesAsync();
        return Ok(new { message = "Rating saved" });
    }

    // ─────────────────────────────────────────────────────────────
    // Private helpers
    // ─────────────────────────────────────────────────────────────
    private static ServiceCommentDto MapComment(ServiceComment c, int? currentUserId)
    {
        var userReaction = currentUserId.HasValue
            ? c.Reactions.FirstOrDefault(r => r.UserId == currentUserId.Value)
            : null;

        return new ServiceCommentDto
        {
            Id = c.Id,
            UserId = c.UserId.ToString(),
            UserName = c.User.FirstName + " " + c.User.LastName,
            Content = c.Content,
            CreatedAt = c.CreatedAt,
            LikesCount = c.Reactions.Count(r => r.IsLike),
            DislikesCount = c.Reactions.Count(r => !r.IsLike),
            UserReaction = userReaction?.IsLike,
            Replies = c.Replies
                .OrderBy(r => r.CreatedAt)
                .Select(r => new ServiceReplyDto
                {
                    Id = r.Id,
                    UserId = r.UserId.ToString(),
                    UserName = r.User.FirstName + " " + r.User.LastName,
                    Content = r.Content,
                    CreatedAt = r.CreatedAt
                }).ToList()
        };
    }
}