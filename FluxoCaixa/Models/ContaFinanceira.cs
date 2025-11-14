using System.ComponentModel.DataAnnotations;

namespace FluxoCaixa.Models
{
    public class ContaFinanceira
    {
        public int ContaFinanceiraId { get; set; }
        [Required(ErrorMessage = "O Campo Nome é obrigatório paiasso.")]
        public string? Nome { get; set; }
        [Required(ErrorMessage = "O Saldo é obrigatório paiassão.")]
        public decimal Saldo { get; set; }
    }
}
