using FormularioIdentificacao.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FormularioIdentificacao.Data
{
    /// <summary>
    /// Interface para repositório de identificação
    /// </summary>
    public interface IIdentificacaoRepository
    {
        Task<Identificacao> ObterPorIdAsync(int id);
        Task<IEnumerable<Identificacao>> ObterPorUsuarioIdAsync(int usuarioId);
        Task<Identificacao> CriarAsync(Identificacao identificacao);
        Task<Identificacao> AtualizarAsync(Identificacao identificacao);
    }
}
