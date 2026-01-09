namespace ScoreClientApi.Application.DTOs
{
    public class ClientServiceResponse
    {

        public int page { get; set; }
        public int per_page { get; set; }
        public int total { get; set; }
        public int total_pages { get; set; }

        public List<Data> datas { get; set; }
       
    }

    public class Data
    {
        public int Id { get; set; }
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Avatar { get; set; }
    }
}
