using ApiConIa.Models;
using Newtonsoft.Json;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace ConsumoApiIA_MVC.Controllers
{
    public class TraduccionController : Controller
    {
        private readonly string endpoint = "https://libretranslate.com/translate";

        public async Task<ActionResult> Index(string texto = "")
        {
            if (string.IsNullOrEmpty(texto))
            {
                // Solo carga la vista vacía
                return View();
            }

            using (var client = new HttpClient())
            {
                var requestBody = new
                {
                    q = texto,
                    source = "auto", 
                    target = "es",
                    format = "text"
                };

                var json = JsonConvert.SerializeObject(requestBody);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync(endpoint, content);
                var jsonResponse = await response.Content.ReadAsStringAsync();

                var resultado = JsonConvert.DeserializeObject<TraduccionResponse>(jsonResponse);
                return View(resultado);
            }
        }
    }
}
