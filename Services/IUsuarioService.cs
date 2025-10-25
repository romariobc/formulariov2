using FormularioIdentificacao.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FormularioIdentificacao.Services
{
    /// <summary>
    /// Interface para serviço de usuários
    /// Aplica princípio de Interface Segregation (SOLID)
    /// </summary>
    public interface IUsuarioService
    {
        Task<Usuario> ObterPorIdAsync(int id);
        Task<Usuario> ObterPorEmailAsync(string email);
        Task<Usuario> ObterPorCPFAsync(string cpf);
        Task<IEnumerable<Usuario>> ObterTodosAsync();
        Task<Usuario> CriarAsync(Usuario usuario);
        Task<Usuario> AtualizarAsync(Usuario usuario);
        Task<bool> DeletarAsync(int id);
        Task<Usuario> AutenticarAsync(string email, string senha);
    }
}
