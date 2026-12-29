using ESAD_CS_R72_M_08_Core_D016_RepoFactory.Models;
using ESAD_CS_R72_M_08_Core_D016_RepoFactory.Models.ViewModel;

namespace ESAD_CS_R72_M_08_Core_D016_RepoFactory.Repositories
{
    public class ProductRepo : IRepo
    {
        private readonly ProductDbContext db;
        public ProductRepo(ProductDbContext db)
        {
            this.db = db;   
            this.db.Database.EnsureCreated();
        }
        public void Delete(int id)
        {
            throw new NotImplementedException();
        }

        public IList<Product> GetAll()
        {
            return db.Products.ToList();
        }

        public Product GetById(int id)
        {
            throw new NotImplementedException();
        }

        public IList<ProductVM> GetData()
        {
            throw new NotImplementedException();
        }

        public void Insert(Product p)
        {
            throw new NotImplementedException();
        }

        public void Update(Product p)
        {
            throw new NotImplementedException();
        }
    }
}
