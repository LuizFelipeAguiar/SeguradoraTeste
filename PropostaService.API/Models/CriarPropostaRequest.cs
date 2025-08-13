using System.ComponentModel.DataAnnotations;

namespace PropostaService.API.Models
{
    /// <summary>
    /// DTO para criação de nova proposta de seguro
    /// </summary>
    public class CriarPropostaRequest
    {
        /// <summary>
        /// Nome completo do cliente
        /// </summary>
        [Required(ErrorMessage = "O nome do cliente é obrigatório")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "O nome deve ter entre 3 e 100 caracteres")]
        public string NomeCliente { get; set; }

        /// <summary>
        /// Documento do cliente (CPF/CNPJ)
        /// </summary>
        [Required(ErrorMessage = "O documento do cliente é obrigatório")]
        [StringLength(20, ErrorMessage = "O documento deve ter no máximo 20 caracteres")]
        public string DocumentoCliente { get; set; }

        /// <summary>
        /// Valor do seguro a ser contratado
        /// </summary>
        [Required(ErrorMessage = "O valor do seguro é obrigatório")]
        [Range(0.01, double.MaxValue, ErrorMessage = "O valor do seguro deve ser maior que zero")]
        public long? ValorSeguro { get; set; }

        
    }
}