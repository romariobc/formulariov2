using System;
using System.ComponentModel.DataAnnotations;

namespace FormularioIdentificacao.Models
{
    /// <summary>
    /// Classe Usuario que herda de Pessoa
    /// Aplica conceito de POO: Herança
    /// </summary>
    public class Usuario : Pessoa
    {
        [Required(ErrorMessage = "O email é obrigatório")]
        [EmailAddress(ErrorMessage = "Email inválido")]
        [StringLength(100)]
        public string Email { get; set; }

        [Required(ErrorMessage = "A senha é obrigatória")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "A senha deve ter no mínimo 6 caracteres")]
        [DataType(DataType.Password)]
        public string Senha { get; set; }

        [Required(ErrorMessage = "O telefone é obrigatório")]
        [Phone(ErrorMessage = "Telefone inválido")]
        [Display(Name = "Telefone")]
        public string Telefone { get; set; }

        [StringLength(9, MinimumLength = 9)]
        [Display(Name = "RG")]
        public string RG { get; set; }

        [Display(Name = "Endereço")]
        public string Endereco { get; set; }

        [Display(Name = "Cidade")]
        public string Cidade { get; set; }

        [StringLength(2)]
        [Display(Name = "Estado")]
        public string Estado { get; set; }

        [RegularExpression(@"^\d{5}-\d{3}$", ErrorMessage = "CEP inválido. Use o formato: 00000-000")]
        public string CEP { get; set; }

        public bool Ativo { get; set; }

        public DateTime? UltimoAcesso { get; set; }

        public Usuario() : base()
        {
            Ativo = true;
        }

        // Implementação do método abstrato - Polimorfismo
        public override bool ValidarIdentificacao()
        {
            // Valida CPF
            if (string.IsNullOrEmpty(CPF) || CPF.Length != 14)
                return false;

            // Valida Email
            if (string.IsNullOrEmpty(Email) || !Email.Contains("@"))
                return false;

            // Valida idade mínima
            if (CalcularIdade() < 18)
                return false;

            return true;
        }

        // Sobrescrita do método - Polimorfismo
        public override string FormatarDados()
        {
            return base.FormatarDados() + $", Email: {Email}, Telefone: {Telefone}";
        }

        // Método específico da classe Usuario - Encapsulamento
        public void RegistrarAcesso()
        {
            UltimoAcesso = DateTime.Now;
        }

        // Método para validar senha
        public bool ValidarSenha(string senhaInformada)
        {
            return this.Senha == senhaInformada;
        }
    }
}
