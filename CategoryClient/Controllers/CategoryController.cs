using CategoryClient.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace CategoryClient.Controllers
{
    public class CategoryController : Controller
    {
        string _apiurl;

        public CategoryController(IConfiguration configuration)
        {
            _apiurl = configuration["ApiUrl"];
        }

        [HttpGet]
        public IActionResult Index()
        {
            List<Category> categories1 = new List<Category>();

            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(_apiurl);

                HttpResponseMessage response = client.GetAsync("Category").Result;

                if (response.IsSuccessStatusCode)
                {
                    var data = response.Content.ReadAsStringAsync().Result;

                    // Deserialize JSON data here
                    categories1 = JsonConvert.DeserializeObject<List<Category>>(data);
                }
            }
            return View(categories1);
        }

        private Category GetById(int id)
        {
            Category category = new Category();

            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(_apiurl);

                HttpResponseMessage response = client.GetAsync($"Category/{id}").Result;

                if (response.IsSuccessStatusCode)
                {
                    var data = response.Content.ReadAsStringAsync().Result;

                    // Deserialize JSON data here
                    category = JsonConvert.DeserializeObject<Category>(data);
                }
            }
            return category;
        }

        [HttpGet]

        public IActionResult Details(int id)
        {
            Category cat = GetById(id);
           
            return View(cat);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]

        public IActionResult Create(Category category)
        {
            using(HttpClient client = new HttpClient())
            {
                if (ModelState.IsValid)
                {
                    client.BaseAddress = new Uri(_apiurl);

                    string json = JsonConvert.SerializeObject(category);

                    StringContent content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

                    HttpResponseMessage responce = client.PostAsync("Category", content).Result;

                    if (responce.IsSuccessStatusCode)
                    {
                        return RedirectToAction("Index");
                    }
                }
               
            }
            return View();
        }

        [HttpGet]

        public IActionResult Edit(int id)
        {
            Category category = GetById(id);

            return View(category);
        }

        [HttpPost]

        public IActionResult Edit(int id , Category category)
        {
            using (HttpClient client = new HttpClient())
            {
                if (ModelState.IsValid)
                {
                    client.BaseAddress = new Uri(_apiurl);

                    string json = JsonConvert.SerializeObject(category);

                    StringContent content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

                    HttpResponseMessage responce = client.PutAsync($"Category/{id}", content).Result;

                    if (responce.IsSuccessStatusCode)
                    {
                        return RedirectToAction("Index");
                    }
                }

            }
            return View();
        }

        [HttpGet]

        public IActionResult Delete(int id)
        {
            Category category = GetById(id);

            return View(category);
        }

        [HttpPost , ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int Id)
        {

            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(_apiurl);

                HttpResponseMessage response =
                    client.DeleteAsync($"Category/{Id}").Result;

                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("Index");
                }

                ViewBag.Error = "Unable to delete category.";
            }

            return RedirectToAction("Index");
        }
    }
}
