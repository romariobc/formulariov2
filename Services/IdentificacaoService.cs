using FormularioIdentificacao.Models;
using FormularioIdentificacao.Data;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FormularioIdentificacao.Services
{
    /// <summary>
    /// Implementação do serviço de identificação
    /// </summary>
    public class IdentificacaoService : IIdentificacaoService
    {
        private readonly IIdentificacaoRepository _repository;

        public IdentificacaoService(IIdentificacaoRepository repository)
        {
            _repository = repository;
        }

        public async Task<Identificacao> ObterPorIdAsync(int id)
        {
            return await _repository.ObterPorIdAsync(id);
        }

        public async Task<IEnumerable<Identificacao>> ObterPorUsuarioIdAsync(int usuarioId)
        {
            return await _repository.ObterPorUsuarioIdAsync(usuarioId);
        }

        public async Task<Identificacao> CriarAsync(Identificacao identificacao)
        {
            if (identificacao == null)
                throw new ArgumentNullException(nameof(identificacao));

            return await _repository.CriarAsync(identificacao);
        }

        public async Task<Identificacao> AtualizarAsync(Identificacao identificacao)
        {
            if (identificacao == null)
                throw new ArgumentNullException(nameof(identificacao));

            return await _repository.AtualizarAsync(identificacao);
        }

        public async Task<bool> VerificarDocumentoAsync(int identificacaoId)
        {
            var identificacao = await _repository.ObterPorIdAsync(identificacaoId);

            if (identificacao == null)
                return false;

            if (!identificacao.DocumentoValido())
                return false;

            identificacao.Verificado = true;
            identificacao.DataVerificacao = DateTime.Now;

            await _repository.AtualizarAsync(identificacao);
            return true;
        }
    }
}
