using MediatR;
using ScoreClientApi.Application.DTOs;

namespace ScoreClientApi.Infraestructure.Commands
{
    public record ValidationClientCommand(string name, string documentId, decimal amount) : IRequest<ClientResponseDto>;
  
}
