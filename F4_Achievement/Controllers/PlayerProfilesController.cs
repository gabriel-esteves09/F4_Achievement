using F4_Achievement.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Authorize]
[ApiController]
[Route("api/player-profiles")]
public class PlayerProfilesController : ControllerBase
{
    private readonly IPlayerProfileService _service;

    public PlayerProfilesController(IPlayerProfileService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var profiles = await _service.GetAllAsync();
        return Ok(profiles);
    }

    [HttpGet("user/{userId:guid}")]
    public async Task<IActionResult> GetByUserId(Guid userId)
    {
        var profile = await _service.GetByUserIdAsync(userId);
        return profile is null ? NotFound() : Ok(profile);
    }
}