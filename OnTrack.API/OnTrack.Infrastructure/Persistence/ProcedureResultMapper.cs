using System.Data;
using System.Data.Common;
using System.Reflection;
using System.Text.Json;

namespace OnTrack.Infrastructure.Persistence;

public class ProcedureResultMapper(DbDataReader reader)
{
    public DbDataReader Reader { get; } = reader ?? throw new ArgumentNullException(nameof(reader));

    public async Task<ICollection<T>> ReadCollectionAsync<T>(CancellationToken cancellationToken = default) where T : new()
    {
        ICollection<T> results = [];

        Dictionary<string, PropertyInfo> _propertyMap = typeof(T).GetProperties()
                                                                 .Where(p => p.CanWrite)
                                                                 .ToDictionary(p => p.Name, StringComparer.OrdinalIgnoreCase);

        while (await Reader.ReadAsync(cancellationToken))
        {
            T t = new();
            for (int i = 0; i < Reader.FieldCount; i++)
            {
                string columnName = Reader.GetName(i);

                if (_propertyMap.TryGetValue(columnName, out PropertyInfo? property))
                {
                    SetPropertyValue(t, columnName, property);
                }
            }
            results.Add(t);
        }

        return results;
    }

    public async Task<long> ReadNumberAsync(CancellationToken cancellationToken = default) => await Reader.ReadAsync(cancellationToken) ? await Reader.GetFieldValueAsync<long>(0) : 0L;

    [System.Diagnostics.CodeAnalysis.SuppressMessage("Style", "IDE0045:Converter em expressão condicional", Justification = "<Pendente>")]
    private void SetPropertyValue<T>(T instance, string columnName, PropertyInfo property)
    {
        if (Reader[columnName] != DBNull.Value)
        {
            Type targetType = Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType;
            object? value;

            if (targetType.IsEnum)
            {
                value = Enum.Parse(targetType, Reader[columnName].ToString()!, true);
            }
            else if (targetType == typeof(string))
            {
                value = Convert.ChangeType(Reader[columnName], targetType);
            }
            else if (targetType.IsClass && targetType != typeof(string))
            {
                value = JsonSerializer.Deserialize(Reader[columnName].ToString()!, targetType);
            }
            else
            {
                value = Convert.ChangeType(Reader[columnName], targetType);
            }

            property.SetValue(instance, value);
        }
    }
}