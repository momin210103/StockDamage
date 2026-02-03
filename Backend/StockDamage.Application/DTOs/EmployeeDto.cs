using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StockDamage.Application.DTOs
{
    public record EmployeeDto
    (
        int EmployeeId,
        string EmployeeName
    );
}