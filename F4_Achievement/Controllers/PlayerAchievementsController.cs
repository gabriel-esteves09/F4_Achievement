using F4_Achievement.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Authorize]
[ApiController]
[Route("api/player-achievements")]
public class PlayerAchievementsController : ControllerBase
{
    private readonly IPlayerAchievementService _service;

    public PlayerAchievementsController(IPlayerAchievementService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var achievements = await _service.GetAllAsync();
        return Ok(achievements);
    }

    [HttpGet("user/{userId:guid}")]
    public async Task<IActionResult> GetByUserId(Guid userId)
    {
        var achievements = await _service.GetByUserIdAsync(userId);
        return Ok(achievements);
    }
}