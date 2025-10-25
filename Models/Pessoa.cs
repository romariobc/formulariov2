using System;
using System.ComponentModel.DataAnnotations;

namespace FormularioIdentificacao.Models
{
    /// <summary>
    /// Classe abstrata base que representa uma pessoa no sistema
    /// Aplica conceitos de POO: Abstração e Encapsulamento
    /// </summary>
    public abstract class Pessoa
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome completo é obrigatório")]
        [StringLength(200, MinimumLength = 3, ErrorMessage = "O nome deve ter entre 3 e 200 caracteres")]
        public string NomeCompleto { get; set; }

        [Required(ErrorMessage = "O CPF é obrigatório")]
        [RegularExpression(@"^\d{3}\.\d{3}\.\d{3}-\d{2}$", ErrorMessage = "CPF inválido. Use o formato: 000.000.000-00")]
        public string CPF { get; set; }

        [Required(ErrorMessage = "A data de nascimento é obrigatória")]
        [DataType(DataType.Date)]
        [Display(Name = "Data de Nascimento")]
        public DateTime DataNascimento { get; set; }

        public DateTime DataCadastro { get; set; }

        public Pessoa()
        {
            DataCadastro = DateTime.Now;
        }

        // Método para calcular idade - Encapsulamento de lógica
        public int CalcularIdade()
        {
            int idade = DateTime.Now.Year - DataNascimento.Year;
            if (DateTime.Now.DayOfYear < DataNascimento.DayOfYear)
                idade--;
            return idade;
        }

        // Método abstrato para validação específica - Polimorfismo
        public abstract bool ValidarIdentificacao();

        // Método virtual para formatar dados - pode ser sobrescrito
        public virtual string FormatarDados()
        {
            return $"Nome: {NomeCompleto}, CPF: {CPF}, Idade: {CalcularIdade()} anos";
        }
    }
}
