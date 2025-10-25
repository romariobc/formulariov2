using FormularioIdentificacao.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FormularioIdentificacao.Data
{
    /// <summary>
    /// Implementação em memória do repositório de identificação
    /// </summary>
    public class IdentificacaoRepository : IIdentificacaoRepository
    {
        private static List<Identificacao> _identificacoes = new List<Identificacao>();
        private static int _proximoId = 1;

        public Task<Identificacao> ObterPorIdAsync(int id)
        {
            var identificacao = _identificacoes.FirstOrDefault(i => i.Id == id);
            return Task.FromResult(identificacao);
        }

        public Task<IEnumerable<Identificacao>> ObterPorUsuarioIdAsync(int usuarioId)
        {
            var identificacoes = _identificacoes.Where(i => i.UsuarioId == usuarioId).ToList();
            return Task.FromResult<IEnumerable<Identificacao>>(identificacoes);
        }

        public Task<Identificacao> CriarAsync(Identificacao identificacao)
        {
            identificacao.Id = _proximoId++;
            identificacao.DataVerificacao = DateTime.Now;
            _identificacoes.Add(identificacao);
            return Task.FromResult(identificacao);
        }

        public Task<Identificacao> AtualizarAsync(Identificacao identificacao)
        {
            var index = _identificacoes.FindIndex(i => i.Id == identificacao.Id);
            if (index != -1)
            {
                _identificacoes[index] = identificacao;
                return Task.FromResult(identificacao);
            }
            return Task.FromResult<Identificacao>(null);
        }
    }
}
