using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Runtime.CompilerServices;
using TradingSystem.API.Models;

namespace TradingSystem.API.Service
{
    public class TradeService
    {
        private readonly string _connectionString;
        public TradeService(IConfiguration config)
        {
            if (config == null)
            {
                throw new System.ArgumentException(nameof(config));
            }
            var cs = config.GetConnectionString("DefaultConnection");
            if (cs == null)
                throw new System.InvalidOperationException("Connection string 'DefaultConnection' is not configured");

            _connectionString = cs;
        }


        public async Task<List<Trade>> GetTradesAsync(TradeFilter filter)
        {
            List<Trade> trades = new List<Trade>();
            filter ??= new TradeFilter();
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("GetTrades", conn);
            try
            {
               
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@DateFrom", SqlDbType.DateTime).Value = filter.DateFrom ?? (object)DBNull.Value;
                cmd.Parameters.Add("@DateTo", SqlDbType.DateTime).Value = filter.DateTo ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Security", SqlDbType.NVarChar, 255).Value = filter.Security ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Portfolio", SqlDbType.NVarChar, 100).Value = filter.Portfolio ?? (object)DBNull.Value;
                cmd.Parameters.Add("@TradeState", SqlDbType.NVarChar, 30).Value = filter.TradeState ?? (object)DBNull.Value;
                cmd.Parameters.Add("@TradeTypeDescription", SqlDbType.NVarChar).Value = filter.TradeTypeDescription ?? (object)DBNull.Value;
                cmd.Parameters.Add("@TradeNo", SqlDbType.NVarChar, 50).Value = filter.TradeNo ?? (object)DBNull.Value;
                cmd.Parameters.Add("@OrderNo", SqlDbType.NVarChar, 50).Value = filter.OrderNo ?? (object)DBNull.Value;
                cmd.Parameters.Add("@LoadCommissions", SqlDbType.Bit).Value = filter.LoadCommissions;

                await conn.OpenAsync();

                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    Trade trade = MapTrades(reader);
                    trades.Add(trade);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(  );
            }
            

            return trades;
        }

        public async Task<bool> ConfirmTradeAsync(string tradeNo)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("ConfirmTrade", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            await conn.OpenAsync();

            cmd.Parameters.Add("@TradeNo", SqlDbType.NVarChar, 50).Value = tradeNo;

            var response = await cmd.ExecuteNonQueryAsync();

            return response > 0;
        }

        public async Task<List<TradeForCalculations>> GetTradesForCalculation(string portfolio, string isin)
        {
            List<TradeForCalculations> tradesForCalculations = new List<TradeForCalculations>();
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("GetTradesForSummaryCal", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@Portfolio", SqlDbType.NVarChar, 100).Value = string.IsNullOrWhiteSpace(portfolio) ? DBNull.Value : portfolio;
            cmd.Parameters.Add("@Isin", SqlDbType.NVarChar, 50).Value = string.IsNullOrWhiteSpace(isin) ? DBNull.Value: isin;
            await conn.OpenAsync();

            using var reader = await cmd.ExecuteReaderAsync();

            while(await reader.ReadAsync())
            {
                var trade = new TradeForCalculations
                {
                    TradeTypeDescription = Convert.ToString(reader["TradeTypeDescription"]) ?? "",
                    Isin = Convert.ToString(reader["Isin"]) ?? "",
                    Portfolio = Convert.ToString(reader["Portfolio"]) ?? "",
                    Price = Convert.ToDecimal(reader["Price"]),
                    Commission = Convert.ToDecimal(reader["Commission"]),
                    Quantity = Convert.ToDecimal(reader["Quantity"])
                };
                tradesForCalculations.Add(trade);
            }
            return tradesForCalculations;
        }

        private Trade MapTrades(SqlDataReader reader)
        {
            return new Trade
            {
                Id = Convert.ToInt32(reader["Id"]),
                TradeNo = reader["TradeNo"].ToString() ?? "",
                OrderNo = reader["OrderNo"].ToString() ?? "",
                TradeDate = Convert.ToDateTime(reader["TradeDate"]),
                TradeState = Convert.ToString(reader["TradeState"]),
                TradeType = Convert.ToInt32(reader["TradeType"]),
                TradeTypeDescription = reader["TradeTypeDescription"].ToString() ?? "",
                SecurityId = Convert.ToInt32(reader["SecurityId"]),
                SecClassificationCode = Convert.ToString(reader["SecClassificationCode"]),
                SecClassificationDescription = Convert.ToString(reader["SecClassificationDescription"]),
                Isin = Convert.ToString(reader["Isin"]),
                SecurityDescription = Convert.ToString(reader["SecurityDescription"]),
                Portfolio = Convert.ToString(reader["Portfolio"]),
                Quantity = Convert.ToDecimal(reader["Quantity"]),
                Price = Convert.ToDecimal(reader["Price"]),
                Currency = Convert.ToString(reader["Currency"]),
                Commission = Convert.ToDecimal(reader["Commission"]),
                CreatedAt = Convert.ToDateTime(reader["TradeDate"])

            };
        }
    }
}