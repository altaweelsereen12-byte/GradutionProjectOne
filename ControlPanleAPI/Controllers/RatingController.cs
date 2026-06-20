// =============================================
// 📁 Controllers/RatingsController.cs
// =============================================

using GraduationProjectDomain.Dtos;
using GraduationProjectDomain.Entity;
using GraduationProjectInfastructure.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Security.Claims;


[ApiController]
[Route("api/[controller]")]
public class RatingsController : ControllerBase
{
    private readonly IRepository<ProductRating> _ratingRepository;
    private readonly IUnitOfWork _unitOfWork;
    private string CurrentUserId =>
       User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    public RatingsController(IRepository<ProductRating> ratingRepository,
        IUnitOfWork unitOfWork) { 
    
    _ratingRepository = ratingRepository;
        _unitOfWork = unitOfWork;
        
    }

   

    // ─────────────────────────────────────────
    // GET api/ratings/product/5
    // ─────────────────────────────────────────
    [HttpGet("product/{productId}")]
    public async Task<IActionResult> GetStats(int productId)
    {
        if (User.Identity.IsAuthenticated)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var ratings = await _ratingRepository.Query()
                .Where(r => r.ProductId == productId)
                .ToListAsync();

            var stats = new RatingStatsDto(
                AverageStars: ratings.Count == 0 ? 0 : Math.Round(ratings.Average(r => r.Stars), 1),
                TotalRatings: ratings.Count,
                UserStars: userId == null ? 0
                    : ratings.FirstOrDefault(r => r.UserId == userId)?.Stars ?? 0
            );

            return Ok(stats);
        }
        else return Ok(new RatingStatsDto(AverageStars:(double)0.0,
                TotalRatings:0, UserStars:0));

    }

    // ─────────────────────────────────────────
    // POST api/ratings        (أضف أو حدّث)
    // ─────────────────────────────────────────
    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Upsert(UpsertRatingDto dto)
    {
        if (dto.Stars < 1 || dto.Stars > 5)
            return BadRequest("the rate should be btween 1 -5");

        var existing = await _ratingRepository.Query()
            .FirstOrDefaultAsync(r =>
                r.ProductId == dto.ProductId &&
                r.UserId ==int.Parse( CurrentUserId));

        if (existing is not null)
        {
            existing.Stars = dto.Stars;
            existing.UpdatedAt = DateTime.UtcNow;
        }
        else
        {
            _ratingRepository.Add(new ProductRating
            {
                ProductId = dto.ProductId,
                UserId = int.Parse(CurrentUserId),
                Stars = dto.Stars
            });
        }

        await _unitOfWork.SaveChangesAsync();
        return NoContent();
    }
}