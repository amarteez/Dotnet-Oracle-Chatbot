using Microsoft.AspNetCore.Mvc;
using OracleRun.Data;
using OracleRun.Models;
using OracleRun.Services;

namespace OracleRun.Controllers;

[ApiController]
[Route("api/chatbot")]
public class ChatbotController : ControllerBase
{
    private readonly ChatService _chatService;
    private readonly OracleRepository _repository;

    public ChatbotController(ChatService chatService, OracleRepository repository)
    {
        _chatService = chatService;
        _repository = repository;
    }

    [HttpPost("consultar")]
    public async Task<IActionResult> Consultar([FromBody] ChatRequest request)
    {
        var ruc = await _chatService.ExtraerRucAsync(request.Mensaje);
        if (ruc is null)
            return BadRequest("No se pudo identificar el RUC.");

        var contribuyente = await _repository.GetContribuyenteByRucAsync(ruc);
        if (contribuyente is null)
            return NotFound("Contribuyente no encontrado.");

        return Ok(contribuyente);
    }
}
