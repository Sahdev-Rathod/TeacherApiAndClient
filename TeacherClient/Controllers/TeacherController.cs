using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using TeacherClient.Models;

namespace TeacherClient.Controllers
{
    public class TeacherController : Controller
    {
        private readonly IConfiguration _configuration;
        private readonly string _apiUrl;
        private readonly HttpClient _httpClient;

        public TeacherController(IConfiguration configuration , IHttpClientFactory httpClientFactory)
        {
            _configuration = configuration;
            _apiUrl = _configuration["ApiUrl"];
            _httpClient = httpClientFactory.CreateClient("TeacherApi");
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            try
            {
                List<Teacher> teachers = new List<Teacher>();

                _httpClient.BaseAddress = new Uri(_apiUrl);

                HttpResponseMessage responce = await _httpClient.GetAsync("Teacher");

                if (responce.IsSuccessStatusCode)
                {
                    var json = await responce.Content.ReadAsStringAsync();

                    teachers = JsonConvert.DeserializeObject<List<Teacher>>(json);
                }

                return View(teachers);
            }
            catch(Exception ex)
            {
                return View("error" , ex.Message);
            }
        }
    }
}
