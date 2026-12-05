using Application.Contracts;
using Application.Games;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/game")]
// No try/catch here, DomainExceptionHandler translates exceptions into HTTP responses.
public class GameController(GameService gameService) : ControllerBase
{
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<GameDto>> Get(Guid id, CancellationToken ct)
        => await gameService.GetGameAsync(id, ct);

    [HttpPost]
    public async Task<ActionResult<GameDto>> Create(CreateGameRequest request, CancellationToken ct)
    {
        var game = await gameService.CreateGameAsync(request, ct);
        return CreatedAtAction(
            nameof(Get), new { id = game.Id }, game);
    }

    [HttpPost("{id:guid}/register")]
    public async Task<ActionResult<RegisterThrowResponse>> Throw(
        Guid id, RegisterThrowRequest request, CancellationToken ct)
        => await gameService.RegisterThrowAsync(id, request, ct);

    [HttpPost("{id:guid}/undo")]
    public async Task<ActionResult<GameDto>> Undo(Guid id, CancellationToken ct)
        => await gameService.UndoLastThrowAsync(id, ct);
}