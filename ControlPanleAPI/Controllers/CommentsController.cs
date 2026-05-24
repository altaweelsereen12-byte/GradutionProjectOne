// =============================================
// 📁 Controllers/CommentsController.cs
// =============================================

using GraduationProjectDomain.Dtos;
using GraduationProjectDomain.Entity;
using GraduationProjectInfastructure.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Security.Claims;


namespace YourProject.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CommentsController : ControllerBase
{
    private readonly IRepository<ProductComment> _commentRepository;
    private readonly IRepository<CommentReply> _replayRepository;
    private readonly IRepository<CommentReaction> _reactionRepository;
    private readonly IRepository<ProductRating> _ratingRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CommentsController( IRepository<ProductComment> commentRepository,
   IRepository<CommentReply> replayRepository,
    IRepository<CommentReaction> reactionRepository,
    IRepository<ProductRating> ratingRepository,
   IUnitOfWork unitOfWork
) {
    
    _commentRepository = commentRepository;
        _replayRepository = replayRepository;   
        _reactionRepository = reactionRepository;   
        _ratingRepository = ratingRepository;   
        _unitOfWork= unitOfWork;    
    }

    // ── مساعد: استخراج UserId من التوكن ──────
    private string CurrentUserId =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    private string CurrentUserName =>
        User.FindFirstValue(ClaimTypes.Name) ?? "مجهول";

    // ─────────────────────────────────────────
    // GET api/comments/product/5
    // ─────────────────────────────────────────
    [HttpGet("product/{productId}")]
    public async Task<IActionResult> GetByProduct(int productId)
    {
    
        if (User.Identity.IsAuthenticated)
        {
            var userId = int.Parse(User?.FindFirstValue(ClaimTypes.NameIdentifier) ?? null);

            var comments = await _commentRepository.Query()
                .Where(c => c.ProductId == productId && !c.IsDeleted)
                .OrderByDescending(c => c.CreatedAt)
                .Select(c => new CommentDto(
                    c.Id,
                    c.ProductId,
                    c.UserId,
                    c.User.Username,
                    c.Content,
                    c.CreatedAt,
                    c.Reactions.Count(r => r.IsLike),
                    c.Reactions.Count(r => !r.IsLike),
                    userId == null ? null
                        : c.Reactions
                            .Where(r => r.UserId == userId)
                            .Select(r => (bool?)r.IsLike)
                            .FirstOrDefault(),
                    c.Replies
                        .Where(r => !r.IsDeleted)
                        .OrderBy(r => r.CreatedAt)
                        .Select(r => new ReplyDto(
                            r.Id, r.CommentId, r.UserId,
                            r.User.Username.ToString(), r.Content, r.CreatedAt))
                        .ToList()
                ))
                .ToListAsync();
            return Ok(comments);

        }
        else
            return Ok(new List<CommentDto>());
    }

    // ─────────────────────────────────────────
    // POST api/comments
    // ─────────────────────────────────────────
    [HttpPost]
    public async Task<IActionResult> Create(CreateCommentDto dto)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

        var comment = new ProductComment
        {
            ProductId = dto.ProductId,
            UserId = userId,
            Content = dto.Content.Trim()
        };
        _commentRepository.Add(comment);
        await _unitOfWork.SaveChangesAsync();
        return Created($"api/comments/{comment.Id}", comment.Id);
    }

    // ─────────────────────────────────────────
    // PUT api/comments/5
    // ─────────────────────────────────────────
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateCommentDto dto)
    {
        var comment = await _commentRepository.Query()
            .FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted);

        if (comment is null) return NotFound();
        if (comment.UserId != int.Parse(CurrentUserId)) return Forbid();

        comment.Content = dto.Content.Trim();
        comment.UpdatedAt = DateTime.UtcNow;
        await _unitOfWork.SaveChangesAsync();
        return NoContent();
    }

    // ─────────────────────────────────────────
    // DELETE api/comments/5
    // ─────────────────────────────────────────
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var comment = await _commentRepository.Query()
            .FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted);

        if (comment is null) return NotFound();
        if (comment.UserId != int.Parse(CurrentUserId)) return Forbid();

        comment.IsDeleted = true;   // Soft delete
        await _unitOfWork.SaveChangesAsync();
        return NoContent();
    }

    // ─────────────────────────────────────────
    // POST api/comments/reply
    // ─────────────────────────────────────────
    [Authorize]
    [HttpPost("reply")]
    public async Task<IActionResult> AddReply(CreateReplyDto dto)
    {
        var exists = await _commentRepository.Query()
            .AnyAsync(c => c.Id == dto.CommentId && !c.IsDeleted);
        if (!exists) return NotFound("التعليق غير موجود");

        var reply = new CommentReply
        {
            CommentId = dto.CommentId,
            UserId = int.Parse(CurrentUserId),
            Content = dto.Content.Trim()
        };
        _replayRepository.Add(reply);
        await _unitOfWork.SaveChangesAsync();
        return Created("", reply.Id);
    }

    // ─────────────────────────────────────────
    // POST api/comments/react
    // إذا تفاعل نفس المستخدم بنفس النوع → احذف (Toggle)
    // إذا تفاعل بنوع مختلف → حدّث
    // ─────────────────────────────────────────
    [HttpPost("react")]
    public async Task<IActionResult> React(ReactDto dto)
    {
        var existing = await _reactionRepository.Query()
            .FirstOrDefaultAsync(r =>
                r.CommentId == dto.CommentId &&
                r.UserId == int.Parse(CurrentUserId));

        if (existing is not null)
        {
            if (existing.IsLike == dto.IsLike)
                _reactionRepository.Delete(existing);  // Toggle off
            else
                existing.IsLike = dto.IsLike;           // تغيير النوع
        }
        else
        {
            _reactionRepository.Add(new CommentReaction
            {
                CommentId = dto.CommentId,
                UserId = int.Parse(CurrentUserId),
                IsLike = dto.IsLike
            });
        }

        await _unitOfWork.SaveChangesAsync();
        return NoContent();
    }
}