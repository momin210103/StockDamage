

using System.ComponentModel.DataAnnotations;

namespace StockDamage.Application.DTOs
{
    public class StockDamageDetailDto
    {

        public int GodownId { get; set; }
        public int SubItemId { get; set; }
        public string? BatchNo { get; set; }
        public int CurrencyId { get; set; }
        [Range(1,int.MaxValue, ErrorMessage ="Quantity must be greater than zero.")]
        public decimal Quantity { get; set; }
        [Range(0.01,double.MaxValue, ErrorMessage ="Rate must be greater than zero.")]
        public decimal Rate { get; set; }
        public decimal ExchangeRate { get; set; }
        public decimal AmountIn { get; set; }
        
    }
}