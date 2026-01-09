using Newtonsoft.Json;
using ScoreClientApi.Application.Abstraction;
using ScoreClientApi.Application.DTOs;
using System.Text;

namespace ScoreClientApi.Infraestructure
{
    public class Service : IService
    {
        private readonly HttpClient _httpClient;
        public Service(HttpClient httpClient) { _httpClient = httpClient; }
        public ClientServiceResponse GetClientScoreAsync()
        {

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://reqres.in/");
                var requestService = new HttpRequestMessage(HttpMethod.Post, "api/users");
                requestService.Content = new StringContent("", Encoding.UTF8, "application/json");
                var response = client.SendAsync(requestService).Result;
                var resultString = response.Content.ReadAsStringAsync().Result;

                var clientData = new ClientServiceResponse();
                clientData = JsonConvert.DeserializeObject<ClientServiceResponse>(resultString);

                return clientData;
            }
        }
    }
}