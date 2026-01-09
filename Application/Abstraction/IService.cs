using ScoreClientApi.Application.DTOs;

namespace ScoreClientApi.Application.Abstraction
{
    public interface IService
    {
        ClientServiceResponse GetClientScoreAsync();
    }
}
