using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Identity.Client;
using Microsoft.VisualBasic;
using StockDamage.Application.DTOs;
using StockDamage.Application.Interfaces;

namespace StockDamage.Infrastructure.Persistence.Repositories
{
    public class DropdownRepository : IDropdownRepository
    {
        private readonly string _connectionString;
        public DropdownRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }
        public async Task<List<CurrencyDto>> GetCurrenciesAsync()
        {
            var list = new List<CurrencyDto>();
            using var con = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("Select CurrencyId,CurrencyName,ConversionRate FROM Currency",con);
            await con.OpenAsync();
            using var rd = await cmd.ExecuteReaderAsync();
            while(await rd.ReadAsync())
            {
                list.Add(new CurrencyDto(rd.GetInt32(0), rd.GetString(1), rd.GetDecimal(2)));

            }
            return list;
        }

        public async Task<List<EmployeeDto>> GetEmployeesAsync()
        {
            var list = new List<EmployeeDto>();
            using var con = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("Select EmployeeId, EmployeeName FROM Employee",con);
            await con.OpenAsync();
            using var rd = await cmd.ExecuteReaderAsync();
            while(await rd.ReadAsync())
            {
                list.Add(new EmployeeDto(rd.GetInt32(0), rd.GetString(1)));
            }
            return list;
        }

        public async Task<List<GodownDto>> GetGodownsAsync()
        {
            var list = new List<GodownDto>();
            using var con = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("Select GodownId, GodownName FROM Godown",con);
            await con.OpenAsync();
            using var rd = await cmd.ExecuteReaderAsync();
            while(await rd.ReadAsync())
            {
                list.Add(new GodownDto(rd.GetInt32(0), rd.GetString(1)));
            }
            return list;
            

        }

        public async Task<List<ItemDto>> GetItemsAsync()
        {
            var list = new List<ItemDto>();
            using var con = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("Select SubItemId,SubItemCode,SubItemName,Unit From SubItemCode",con);
            await con.OpenAsync();
            using var rd = await cmd.ExecuteReaderAsync();
            while(await rd.ReadAsync())
            {
                list.Add(new ItemDto(rd.GetInt32(0),rd.GetString(1),rd.GetString(2), rd.GetString(3)));
            }
            return list;
        }
    

        
        public async Task<decimal> GetStockAsync(string subItemCode)
        {
            using var con = new  SqlConnection(_connectionString);
            using var cmd = new SqlCommand(@"Select ISNULL (StockQty,0) FROM Stock WHERE subItemCode = @subItemCode", con);
            cmd.Parameters.Add("@SubItemCode", SqlDbType.VarChar)
                  .Value = subItemCode;
            await con.OpenAsync();
            var result = await cmd.ExecuteScalarAsync();
            return Convert.ToDecimal(result);
        }
    
    public async Task<string> GenerateVoucherAsync()
{
    using var con = new SqlConnection(_connectionString);

    using var cmd = new SqlCommand(
        @"SELECT TOP 1 VoucherNo
          FROM StockDamageHeader
          WHERE VoucherNo LIKE 'SD-%'
          ORDER BY CreatedAt DESC",
        con
    );

    await con.OpenAsync();

    var result = await cmd.ExecuteScalarAsync();
    var lastVoucher = result?.ToString();

    var today = DateTime.UtcNow.ToString("ddMMyyyy");

    int nextNumber = 1;

    if (!string.IsNullOrWhiteSpace(lastVoucher))
    {
        var lastPart = lastVoucher.Split('-').Last();

        if (int.TryParse(lastPart, out int parsedNumber))
        {
            nextNumber = parsedNumber + 1;
        }
    }

    var voucher = $"SD-{today}-{nextNumber:D3}";
    return voucher;
}

    
    
    }
}