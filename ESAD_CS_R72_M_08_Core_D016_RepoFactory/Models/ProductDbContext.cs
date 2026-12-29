using Microsoft.EntityFrameworkCore;

namespace ESAD_CS_R72_M_08_Core_D016_RepoFactory.Models
{
    public class ProductDbContext:DbContext
    {
        public ProductDbContext(DbContextOptions<ProductDbContext> options):base(options)
        {
            
        }
        public DbSet<Product> Products { get; set; }
    }
}
