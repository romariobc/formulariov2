using FormularioIdentificacao.Models;
using FormularioIdentificacao.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FormularioIdentificacao.Services
{
    /// <summary>
    /// Implementação do serviço de usuários
    /// Aplica conceitos de POO: Encapsulamento e Single Responsibility
    /// </summary>
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioRepository _repository;

        // Injeção de dependência
        public UsuarioService(IUsuarioRepository repository)
        {
            _repository = repository;
        }

        public async Task<Usuario> ObterPorIdAsync(int id)
        {
            return await _repository.ObterPorIdAsync(id);
        }

        public async Task<Usuario> ObterPorEmailAsync(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email não pode ser vazio", nameof(email));

            return await _repository.ObterPorEmailAsync(email);
        }

        public async Task<Usuario> ObterPorCPFAsync(string cpf)
        {
            if (string.IsNullOrWhiteSpace(cpf))
                throw new ArgumentException("CPF não pode ser vazio", nameof(cpf));

            return await _repository.ObterPorCPFAsync(cpf);
        }

        public async Task<IEnumerable<Usuario>> ObterTodosAsync()
        {
            return await _repository.ObterTodosAsync();
        }

        public async Task<Usuario> CriarAsync(Usuario usuario)
        {
            if (usuario == null)
                throw new ArgumentNullException(nameof(usuario));

            // Valida identificação antes de criar
            if (!usuario.ValidarIdentificacao())
                throw new InvalidOperationException("Dados de identificação inválidos");

            // Verifica se email já existe
            var emailExiste = await _repository.ObterPorEmailAsync(usuario.Email);
            if (emailExiste != null)
                throw new InvalidOperationException("Email já cadastrado");

            // Verifica se CPF já existe
            var cpfExiste = await _repository.ObterPorCPFAsync(usuario.CPF);
            if (cpfExiste != null)
                throw new InvalidOperationException("CPF já cadastrado");

            return await _repository.CriarAsync(usuario);
        }

        public async Task<Usuario> AtualizarAsync(Usuario usuario)
        {
            if (usuario == null)
                throw new ArgumentNullException(nameof(usuario));

            var usuarioExistente = await _repository.ObterPorIdAsync(usuario.Id);
            if (usuarioExistente == null)
                throw new InvalidOperationException("Usuário não encontrado");

            return await _repository.AtualizarAsync(usuario);
        }

        public async Task<bool> DeletarAsync(int id)
        {
            var usuario = await _repository.ObterPorIdAsync(id);
            if (usuario == null)
                return false;

            return await _repository.DeletarAsync(id);
        }

        public async Task<Usuario> AutenticarAsync(string email, string senha)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(senha))
                return null;

            var usuario = await _repository.ObterPorEmailAsync(email);

            if (usuario == null)
                return null;

            // Valida senha usando o método da classe Usuario
            if (!usuario.ValidarSenha(senha))
                return null;

            if (!usuario.Ativo)
                return null;

            return usuario;
        }
    }
}
