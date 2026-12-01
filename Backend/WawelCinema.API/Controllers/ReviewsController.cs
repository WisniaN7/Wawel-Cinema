using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WawelCinema.DTOs.Reviews;
using WawelCinema.Extensions;
using WawelCinema.Interfaces;
using WawelCinema.Mappers;
using WawelCinema.Models;

namespace WawelCinema.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReviewsController : ControllerBase {
    private readonly IRepository<Review> _reviewsRepository;
    private readonly IMoviesRepository _moviesRepository;
    private readonly UserManager<CinemaUser> _userManager;

    public ReviewsController(IRepository<Review> reviewsRepository, IMoviesRepository moviesRepository, UserManager<CinemaUser> userManager) {
        _reviewsRepository = reviewsRepository;
        _moviesRepository = moviesRepository;
        _userManager = userManager;
    }

    [HttpGet]
    public async Task<IActionResult> GetReviews() {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        List<Review> reviews = await _reviewsRepository.GetAllAsync();
        IEnumerable<ReviewDTO> reviewsDTO = reviews.Select(review => review.ToReviewDTO());
        return Ok(reviewsDTO);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetReviewById([FromRoute] int id) {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        Review? review = await _reviewsRepository.GetByIdAsync(id);

        if (review is null)
            return NotFound();

        return Ok(review.ToReviewDTO());
    }

    [HttpPost("{movieId:int}")]
    public async Task<IActionResult> CreateReview([FromRoute] int movieId, [FromBody] CreateReviewRequestDTO createReviewRequestDTO) {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        if (!await _moviesRepository.MovieExists(movieId))
            return BadRequest($"Movie with ID {movieId} does not exist.");
        
        string? username = User.GetUsername();
        
        if (username is null)
            return Unauthorized("User is not authenticated.");
        
        CinemaUser? user = await _userManager.FindByNameAsync(username);
        
        if (user is null)
            return Unauthorized("User is not authenticated.");
        
        var review = createReviewRequestDTO.ToReview(movieId);
        review.UserId = user.Id;
        await _reviewsRepository.CreateAsync(review);
        return CreatedAtAction(nameof(GetReviewById), new { id = review.Id }, review.ToReviewDTO());
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateReview([FromRoute] int id, [FromBody] UpdateReviewRequestDTO updateReviewRequestDTO) {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        Review? review = await _reviewsRepository.UpdateAsync(id, updateReviewRequestDTO.ToReview());
        return review is null ? NotFound() : Ok(review.ToReviewDTO());
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteReview([FromRoute] int id) {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        Review? review = await _reviewsRepository.DeleteAsync(id);
        return review is null ? NotFound() : NoContent();
    }
}