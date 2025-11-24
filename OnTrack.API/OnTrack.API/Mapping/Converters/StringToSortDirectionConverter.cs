using AutoMapper;
using System.ComponentModel;

namespace OnTrack.API.Mapping.Converters;

public class StringToSortDirectionConverter : ITypeConverter<string, ListSortDirection>
{
    public ListSortDirection Convert(string source, ListSortDirection destination, ResolutionContext context)
    {
        return (source?.ToLower(System.Globalization.CultureInfo.CurrentCulture)) switch
        {
            "desc" or "descending" => ListSortDirection.Descending,
            "asc" or "ascending" or _ => ListSortDirection.Ascending,
        };
    }
}
