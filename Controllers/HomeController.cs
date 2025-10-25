using Microsoft.AspNetCore.Mvc;

namespace FormularioIdentificacao.Controllers
{
    /// <summary>
    /// Controller principal da aplicação
    /// </summary>
    public class HomeController : Controller
    {
        // GET: /Home/Index ou /
        public IActionResult Index()
        {
            return RedirectToAction("Login", "Usuario");
        }

        // GET: /Home/Sobre
        public IActionResult Sobre()
        {
            return View();
        }

        // GET: /Home/Contato
        public IActionResult Contato()
        {
            return View();
        }

        // GET: /Home/Erro
        public IActionResult Erro()
        {
            return View();
        }
    }
}
