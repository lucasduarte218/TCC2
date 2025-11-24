using OnTrack.API.Entities.Contracts;
using OnTrack.Application.Entities.Address;

namespace OnTrack.API.Entities.Companies.Responses;

public class GetCompanyResponse
{
    public required long CompanyId { get; init; }
    public required string Name { get; init; }
    public string? Cnpj { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? SocialMedia { get; set; }
    public string? PixKey { get; set; }
    public AddressDTO? Address { get; set; }
    public GetContractResponse? Contract { get; set; }
}