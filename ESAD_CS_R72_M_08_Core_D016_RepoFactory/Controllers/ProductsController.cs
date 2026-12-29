using ESAD_CS_R72_M_08_Core_D016_RepoFactory.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace ESAD_CS_R72_M_08_Core_D016_RepoFactory.Controllers
{
    public class ProductsController : Controller
    {
        IRepo repo;
        public ProductsController(IRepo repo)
        {
            this.repo = repo;   
        }
        public IActionResult Index()
        {
            return View(this.repo.GetAll());
        }
    }
}
