using Microsoft.AspNetCore.Mvc;
using RepositoryPatternEx.Models;
using RepositoryPatternEx.Repositories;

namespace RepositoryPatternEx.Controllers
{
    public class HomeController : Controller
    {
        IProductRepo repo;
        public HomeController(IProductRepo temp)
        {
            repo = temp;
        }
        public IActionResult Index()
        {
            var res = repo.GetProducts();
            return View(res);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }


        [HttpPost]
        public IActionResult Create(Product rec)
        {
            if (ModelState.IsValid)
            {
                this.repo.AddProduct(rec);
                return RedirectToAction("Index");
            }
            return View(rec);
        }


    }
}
