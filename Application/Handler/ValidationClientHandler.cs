using MediatR;
using Newtonsoft.Json;
using ScoreClientApi.Application.Abstraction;
using ScoreClientApi.Application.DTOs;
using ScoreClientApi.Infraestructure;
using ScoreClientApi.Infraestructure.Commands;
using System.Text;


namespace ScoreClientApi.Application.Handler
{
    public class ValidationClientHandler : IRequestHandler<ValidationClientCommand, ClientResponseDto>
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ValidationClientHandler> _logger;

        public ValidationClientHandler(ApplicationDbContext context, ILogger<ValidationClientHandler> logger)
        {
            _context = context;
            _logger = logger;
        }

        //Validar Cliente
        async Task<ClientResponseDto> IRequestHandler<ValidationClientCommand, ClientResponseDto>.Handle(ValidationClientCommand request, CancellationToken cancellationToken)
        {
            //consumir API externa

            try
            {
                var clientDto = new ClientDto();

                using (var client = new HttpClient())
                {
                    client.BaseAddress = new Uri("https://reqres.in/");
                    client.DefaultRequestHeaders.Add("x-api-key", "reqres-free-v1");
                    var requestService = new HttpRequestMessage(HttpMethod.Post, "api/users");
                    requestService.Content = new StringContent(clientDto.ToString(), Encoding.UTF8, "application/json");
                    var response = client.SendAsync(requestService).Result;
                    var resultString = response.Content.ReadAsStringAsync().Result;

                    var clientData = new ClientServiceResponse();
                    clientData = JsonConvert.DeserializeObject<ClientServiceResponse>(resultString);


                    string decision = string.Empty;
                    if (clientData.datas == null) decision = "Rechazado";

                    var clientSearch = clientData.datas.Where(c => c.FirstName == request.name).FirstOrDefault();
                    if (clientSearch != null && clientSearch.Id >= 700) decision = "Aprovado";

                    _context.Clients.Add(new Domain.Client
                    {
                        Name = request.name,
                        Document = request.documentId,
                        Decision = decision
                    });

                    await _context.SaveChangesAsync(cancellationToken);

                    return new ClientResponseDto { 
                      Name = request.name
                    };
                }

            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
    }
}
