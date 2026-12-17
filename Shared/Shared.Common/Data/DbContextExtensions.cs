using Microsoft.EntityFrameworkCore;
using System.Data.Common;
namespace VatanAI.Shared.Common.Data;

public static class DbContextExtensions
{
    /// <summary>
    /// Asynchronously retrieves the next value from a specified PostgreSQL sequence using the provided database
    /// context.
    /// </summary>
    public static async Task<long> GetNextPostgressSequenceValue(this DbContext dbContext, string sequenceName)
    {
        var connection = dbContext.Database.GetDbConnection();
        using (DbCommand cmd = connection.CreateCommand())
        {
            if (connection.State == System.Data.ConnectionState.Closed)
            {
                await dbContext.Database.OpenConnectionAsync();
            }

            cmd.CommandText = $"select nextval('\"{sequenceName}\"')";
            DbDataReader reader = await cmd.ExecuteReaderAsync();
            await reader.ReadAsync();
            var next = (long)reader.GetValue(0);
            await connection.CloseAsync();
            return next;
        }
    }

}
