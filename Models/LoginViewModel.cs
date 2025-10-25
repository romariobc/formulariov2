using System.ComponentModel.DataAnnotations;

namespace FormularioIdentificacao.Models
{
    /// <summary>
    /// ViewModel para o formulário de Login
    /// Aplica conceito de separação de responsabilidades
    /// </summary>
    public class LoginViewModel
    {
        [Required(ErrorMessage = "O email é obrigatório")]
        [EmailAddress(ErrorMessage = "Email inválido")]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "A senha é obrigatória")]
        [DataType(DataType.Password)]
        [Display(Name = "Senha")]
        public string Senha { get; set; }

        [Display(Name = "Lembrar-me")]
        public bool LembrarMe { get; set; }

        public string ReturnUrl { get; set; }
    }
}
