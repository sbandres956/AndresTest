using Microsoft.EntityFrameworkCore;
using ScoreClientApi.Domain;

namespace ScoreClientApi.Infraestructure
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<Client> Clients { get; set; }

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
    }
}
