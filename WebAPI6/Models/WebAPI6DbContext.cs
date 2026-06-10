using Microsoft.EntityFrameworkCore;

namespace WebAPI6.Models
{
    public class WebAPI6Context : DbContext
    {
        public WebAPI6Context(DbContextOptions<WebAPI6Context> options) : base(options)
        {
        }

        public DbSet<User> User { get; set; }
        public DbSet<Company> Company { get; set; }
        public DbSet<Invoice> Invoice { get; set; }
        public DbSet<InvoiceItem> InvoiceItem { get; set; }

        public DbSet<Client> Client { get; set; }



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

        }
    }
}
