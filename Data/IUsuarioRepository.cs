using FormularioIdentificacao.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FormularioIdentificacao.Data
{
    /// <summary>
    /// Interface para repositório de usuários
    /// Aplica padrão Repository
    /// </summary>
    public interface IUsuarioRepository
    {
        Task<Usuario> ObterPorIdAsync(int id);
        Task<Usuario> ObterPorEmailAsync(string email);
        Task<Usuario> ObterPorCPFAsync(string cpf);
        Task<IEnumerable<Usuario>> ObterTodosAsync();
        Task<Usuario> CriarAsync(Usuario usuario);
        Task<Usuario> AtualizarAsync(Usuario usuario);
        Task<bool> DeletarAsync(int id);
    }
}
