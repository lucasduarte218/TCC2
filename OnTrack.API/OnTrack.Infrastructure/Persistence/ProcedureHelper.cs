using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Data.Common;

namespace OnTrack.Infrastructure.Persistence;

public static class ProcedureHelper
{
    public static async Task<ICollection<T>> RunProcedureCollection<T>(this DbContext context,
                                                                       string procedureName,
                                                                       IDictionary<string, object> parameters,
                                                                       CancellationToken cancellationToken = default) where T : new()
    {
        DbConnection connection = context.Database.GetDbConnection();

        using DbCommand command = connection.CreateCommand();
        command.CommandText = procedureName;
        command.CommandType = CommandType.StoredProcedure;

        if (parameters != null)
        {
            foreach ((string key, object value) in parameters)
            {
                command.Parameters.Add(new SqlParameter("param" + key, value));
            }
        }
        try
        {
            if (connection.State == ConnectionState.Closed)
            {
                await connection.OpenAsync(cancellationToken);
            }

            using DbDataReader reader = await command.ExecuteReaderAsync(cancellationToken);

            ProcedureResultMapper resultReader = new(reader);

            ICollection<T> result = await resultReader.ReadCollectionAsync<T>(cancellationToken);

            await reader.CloseAsync();

            return result;
        }
        finally
        {
            await connection.CloseAsync();
        }
    }

    public static async Task<T?> RunProcedureObject<T>(this DbContext context,
                                                      string procedureName,
                                                      IDictionary<string, object> parameters,
                                                      CancellationToken cancellationToken) where T : new()
        => (await context.RunProcedureCollection<T>(procedureName, parameters, cancellationToken)).FirstOrDefault();
}