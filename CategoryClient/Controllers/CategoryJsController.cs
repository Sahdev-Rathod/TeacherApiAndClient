using CategoryClient.Models;
using Microsoft.AspNetCore.Mvc;

namespace CategoryClient.Controllers
{
    public class CategoryJsController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            ViewBag.CategoryId = id;

            return View();
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Edit(int id)
        { 
            ViewBag.CategoryId = id;
            return View();
        }

        
        [HttpGet]
        public IActionResult Delete(int id)
        { 
            ViewBag.CategoryId = id;
            return View();
        }


    }
}
