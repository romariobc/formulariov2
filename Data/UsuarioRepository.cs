using FormularioIdentificacao.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FormularioIdentificacao.Data
{
    /// <summary>
    /// Implementação em memória do repositório de usuários
    /// Em produção, seria substituído por implementação com Entity Framework ou outro ORM
    /// </summary>
    public class UsuarioRepository : IUsuarioRepository
    {
        private static List<Usuario> _usuarios = new List<Usuario>();
        private static int _proximoId = 1;

        public Task<Usuario> ObterPorIdAsync(int id)
        {
            var usuario = _usuarios.FirstOrDefault(u => u.Id == id);
            return Task.FromResult(usuario);
        }

        public Task<Usuario> ObterPorEmailAsync(string email)
        {
            var usuario = _usuarios.FirstOrDefault(u =>
                u.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
            return Task.FromResult(usuario);
        }

        public Task<Usuario> ObterPorCPFAsync(string cpf)
        {
            var usuario = _usuarios.FirstOrDefault(u => u.CPF == cpf);
            return Task.FromResult(usuario);
        }

        public Task<IEnumerable<Usuario>> ObterTodosAsync()
        {
            return Task.FromResult<IEnumerable<Usuario>>(_usuarios);
        }

        public Task<Usuario> CriarAsync(Usuario usuario)
        {
            usuario.Id = _proximoId++;
            usuario.DataCadastro = DateTime.Now;
            _usuarios.Add(usuario);
            return Task.FromResult(usuario);
        }

        public Task<Usuario> AtualizarAsync(Usuario usuario)
        {
            var index = _usuarios.FindIndex(u => u.Id == usuario.Id);
            if (index != -1)
            {
                _usuarios[index] = usuario;
                return Task.FromResult(usuario);
            }
            return Task.FromResult<Usuario>(null);
        }

        public Task<bool> DeletarAsync(int id)
        {
            var usuario = _usuarios.FirstOrDefault(u => u.Id == id);
            if (usuario != null)
            {
                _usuarios.Remove(usuario);
                return Task.FromResult(true);
            }
            return Task.FromResult(false);
        }
    }
}
