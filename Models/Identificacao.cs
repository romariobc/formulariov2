using System;
using System.ComponentModel.DataAnnotations;

namespace FormularioIdentificacao.Models
{
    /// <summary>
    /// Classe para representar dados de identificação do formulário
    /// Aplica conceitos de POO: Encapsulamento e Composição
    /// </summary>
    public class Identificacao
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int UsuarioId { get; set; }

        // Composição - Identificacao possui um Usuario
        public Usuario Usuario { get; set; }

        [Display(Name = "Tipo de Documento")]
        public TipoDocumento TipoDocumento { get; set; }

        [Display(Name = "Número do Documento")]
        [Required(ErrorMessage = "O número do documento é obrigatório")]
        public string NumeroDocumento { get; set; }

        [Display(Name = "Órgão Emissor")]
        public string OrgaoEmissor { get; set; }

        [Display(Name = "Data de Emissão")]
        [DataType(DataType.Date)]
        public DateTime? DataEmissao { get; set; }

        [Display(Name = "Data de Validade")]
        [DataType(DataType.Date)]
        public DateTime? DataValidade { get; set; }

        public bool Verificado { get; set; }

        public DateTime DataVerificacao { get; set; }

        public Identificacao()
        {
            Verificado = false;
            DataVerificacao = DateTime.Now;
        }

        // Método para verificar se o documento está válido
        public bool DocumentoValido()
        {
            if (DataValidade.HasValue)
            {
                return DataValidade.Value > DateTime.Now;
            }
            return true;
        }

        // Método para obter descrição completa
        public string ObterDescricaoCompleta()
        {
            return $"{TipoDocumento}: {NumeroDocumento} - Emissor: {OrgaoEmissor}";
        }
    }

    /// <summary>
    /// Enumeração para tipos de documentos
    /// </summary>
    public enum TipoDocumento
    {
        [Display(Name = "CPF")]
        CPF = 1,

        [Display(Name = "RG")]
        RG = 2,

        [Display(Name = "CNH")]
        CNH = 3,

        [Display(Name = "Passaporte")]
        Passaporte = 4,

        [Display(Name = "Título de Eleitor")]
        TituloEleitor = 5
    }
}
