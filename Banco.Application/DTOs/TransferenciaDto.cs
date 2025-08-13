namespace Banco.Application.DTOs;

public record TransferenciaDto(Guid ContaOrigemId, Guid ContaDestinoId, decimal Valor);
