using CadastraAqui.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CadastraAqui.Infra.Data
{
    public class MyDbContext : DbContext
    {
        public MyDbContext(DbContextOptions<MyDbContext> options)
            : base(options)
        {
        }
        public DbSet<Produto> Produtos => Set<Produto>();
    }
}
