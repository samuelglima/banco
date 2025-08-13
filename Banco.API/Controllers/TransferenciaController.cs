using Banco.Application.DTOs;
using Banco.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Banco.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TransferenciaController : ControllerBase
{
    private readonly TransferenciaAppService _appService;

    public TransferenciaController(TransferenciaAppService appService)
    {
        _appService = appService;
    }

    [HttpPost]
    public IActionResult Post([FromBody] TransferenciaDto dto)
    {
        _appService.Executar(dto);
        return Ok("Transferência realizada com sucesso");
    }
}
