using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using StockDamage.Application.DTOs;
using StockDamage.Application.Interfaces;

namespace StockDamage.Infrastructure.Persistence.Repositories;

public class StockDamageRepository : IStockDamageRepository
{
    private readonly string _connectionString;

    public StockDamageRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")!;
    }

    public async Task SaveAsync(StockDamageDto dto)
    {
        using var con = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand("dbo.SP_StockDamage_Save", con)
        {
            CommandType = CommandType.StoredProcedure
        };

        cmd.Parameters.AddWithValue("@VoucherNo", dto.VoucherNo);
        cmd.Parameters.AddWithValue("@DamageDate", dto.DamageDate.Date);
        cmd.Parameters.AddWithValue("@EmployeeId", dto.EmployeeId);
        cmd.Parameters.AddWithValue("@Comments", dto.Comments ?? "");
        cmd.Parameters.AddWithValue("@TotalAmount", dto.TotalAmount);

        // TVP
        var table = new DataTable();
        table.Columns.Add("GodownId", typeof(int));
        table.Columns.Add("SubItemId", typeof(int));
        table.Columns.Add("BatchNo", typeof(string));
        table.Columns.Add("CurrencyId", typeof(int));
        table.Columns.Add("Quantity", typeof(decimal));
        table.Columns.Add("Rate", typeof(decimal));
        table.Columns.Add("ExchangeRate", typeof(decimal));
        table.Columns.Add("AmountIn", typeof(decimal));

        foreach (var d in dto.Details)
        {
            table.Rows.Add(
                d.GodownId,
                d.SubItemId,
                d.BatchNo ?? "NA",
                d.CurrencyId,
                d.Quantity,
                d.Rate,
                d.ExchangeRate,
                d.AmountIn
            );
        }
        Console.WriteLine(table.Rows.Count);

        var tvp = cmd.Parameters.AddWithValue("@Details", table);
        tvp.SqlDbType = SqlDbType.Structured;
        tvp.TypeName = "dbo.StockDamageDetailsType";

        await con.OpenAsync();
        await cmd.ExecuteNonQueryAsync();
    }
}
