using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace StockDamage.Application.DTOs
{
    public class StockDamageDto
    {
        public string? VoucherNo { get; set; }
        public DateTime DamageDate { get; set; }
        [Required]
        [Range(1,int.MaxValue, ErrorMessage ="EmployeeId is required.")]
        public int EmployeeId { get; set; }
        public string? Comments { get; set; }
        public decimal TotalAmount { get; set; }
        public List<StockDamageDetailDto> Details { get; set; } = [];
    }
}