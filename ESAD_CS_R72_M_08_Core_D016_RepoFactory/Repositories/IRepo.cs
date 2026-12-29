using ESAD_CS_R72_M_08_Core_D016_RepoFactory.Models;
using ESAD_CS_R72_M_08_Core_D016_RepoFactory.Models.ViewModel;

namespace ESAD_CS_R72_M_08_Core_D016_RepoFactory.Repositories
{
    public interface IRepo
    {
        IList<Product> GetAll();
        Product GetById(int id);
        IList<ProductVM> GetData();
        void Insert(Product p);
        void Update(Product p);
        void Delete(int id);
    }
}
