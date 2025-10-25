using FormularioIdentificacao.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FormularioIdentificacao.Services
{
    /// <summary>
    /// Interface para serviço de identificação
    /// </summary>
    public interface IIdentificacaoService
    {
        Task<Identificacao> ObterPorIdAsync(int id);
        Task<IEnumerable<Identificacao>> ObterPorUsuarioIdAsync(int usuarioId);
        Task<Identificacao> CriarAsync(Identificacao identificacao);
        Task<Identificacao> AtualizarAsync(Identificacao identificacao);
        Task<bool> VerificarDocumentoAsync(int identificacaoId);
    }
}
