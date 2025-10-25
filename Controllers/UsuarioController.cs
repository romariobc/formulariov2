using Microsoft.AspNetCore.Mvc;
using FormularioIdentificacao.Models;
using FormularioIdentificacao.Services;
using System;
using System.Threading.Tasks;

namespace FormularioIdentificacao.Controllers
{
    /// <summary>
    /// Controller para gerenciar operações de usuário
    /// Aplica padrão MVC e princípios de POO
    /// </summary>
    public class UsuarioController : Controller
    {
        private readonly IUsuarioService _usuarioService;
        private readonly IIdentificacaoService _identificacaoService;

        // Injeção de dependência - Princípio de Inversão de Dependência (SOLID)
        public UsuarioController(IUsuarioService usuarioService, IIdentificacaoService identificacaoService)
        {
            _usuarioService = usuarioService;
            _identificacaoService = identificacaoService;
        }

        // GET: /Usuario/Index
        [HttpGet]
        public IActionResult Index()
        {
            return RedirectToAction("Login");
        }

        // GET: /Usuario/Login
        [HttpGet]
        public IActionResult Login(string returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        // POST: /Usuario/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var usuario = await _usuarioService.AutenticarAsync(model.Email, model.Senha);

                if (usuario == null)
                {
                    ModelState.AddModelError("", "Email ou senha inválidos");
                    return View(model);
                }

                if (!usuario.ValidarIdentificacao())
                {
                    ModelState.AddModelError("", "Usuário com identificação inválida");
                    return View(model);
                }

                // Registra o acesso do usuário
                usuario.RegistrarAcesso();
                await _usuarioService.AtualizarAsync(usuario);

                // Aqui você implementaria a lógica de autenticação (cookies, JWT, etc)
                TempData["Sucesso"] = $"Bem-vindo, {usuario.NomeCompleto}!";
                return RedirectToAction("Perfil", new { id = usuario.Id });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Erro ao processar login: " + ex.Message);
                return View(model);
            }
        }

        // GET: /Usuario/Cadastro
        [HttpGet]
        public IActionResult Cadastro()
        {
            return View();
        }

        // POST: /Usuario/Cadastro
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cadastro(CadastroViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                // Verifica se email já existe
                var usuarioExistente = await _usuarioService.ObterPorEmailAsync(model.Email);
                if (usuarioExistente != null)
                {
                    ModelState.AddModelError("Email", "Este email já está cadastrado");
                    return View(model);
                }

                // Verifica se CPF já existe
                var cpfExistente = await _usuarioService.ObterPorCPFAsync(model.CPF);
                if (cpfExistente != null)
                {
                    ModelState.AddModelError("CPF", "Este CPF já está cadastrado");
                    return View(model);
                }

                // Cria novo usuário usando POO
                var novoUsuario = new Usuario
                {
                    NomeCompleto = model.NomeCompleto,
                    CPF = model.CPF,
                    RG = model.RG,
                    DataNascimento = model.DataNascimento,
                    Email = model.Email,
                    Telefone = model.Telefone,
                    Endereco = model.Endereco,
                    Cidade = model.Cidade,
                    Estado = model.Estado,
                    CEP = model.CEP,
                    Senha = model.Senha, // Em produção, criptografar a senha
                    Ativo = true
                };

                // Valida identificação antes de salvar
                if (!novoUsuario.ValidarIdentificacao())
                {
                    ModelState.AddModelError("", "Dados de identificação inválidos. Verifique CPF, email e idade.");
                    return View(model);
                }

                // Salva o usuário
                var usuarioCriado = await _usuarioService.CriarAsync(novoUsuario);

                // Cria registro de identificação
                var identificacao = new Identificacao
                {
                    UsuarioId = usuarioCriado.Id,
                    Usuario = usuarioCriado,
                    TipoDocumento = TipoDocumento.CPF,
                    NumeroDocumento = model.CPF,
                    Verificado = false
                };

                await _identificacaoService.CriarAsync(identificacao);

                TempData["Sucesso"] = "Cadastro realizado com sucesso! Faça login para continuar.";
                return RedirectToAction("Login");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Erro ao processar cadastro: " + ex.Message);
                return View(model);
            }
        }

        // GET: /Usuario/Perfil
        [HttpGet]
        public async Task<IActionResult> Perfil(int id)
        {
            try
            {
                var usuario = await _usuarioService.ObterPorIdAsync(id);

                if (usuario == null)
                {
                    return NotFound();
                }

                return View(usuario);
            }
            catch (Exception ex)
            {
                TempData["Erro"] = "Erro ao carregar perfil: " + ex.Message;
                return RedirectToAction("Login");
            }
        }

        // GET: /Usuario/Logout
        [HttpGet]
        public IActionResult Logout()
        {
            // Aqui você implementaria a lógica de logout
            TempData["Sucesso"] = "Logout realizado com sucesso!";
            return RedirectToAction("Login");
        }

        // GET: /Usuario/VerificarIdentificacao
        [HttpGet]
        public async Task<IActionResult> VerificarIdentificacao(int usuarioId)
        {
            try
            {
                var identificacoes = await _identificacaoService.ObterPorUsuarioIdAsync(usuarioId);
                return View(identificacoes);
            }
            catch (Exception ex)
            {
                TempData["Erro"] = "Erro ao carregar identificações: " + ex.Message;
                return RedirectToAction("Perfil", new { id = usuarioId });
            }
        }
    }
}
