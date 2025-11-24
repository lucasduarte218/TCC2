using OnTrack.Application.Entities.Address;
using OnTrack.Application.Entities.Contracts;

namespace OnTrack.Application.Entities.Companies;

public class GetCompanyResultDTO
{
    public required long CompanyId { get; set; }
    public required string Name { get; set; }
    public string? Cnpj { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? SocialMedia { get; set; }
    public string? PixKey { get; set; }
    public AddressDTO? Address { get; set; }
    public GetContractResultDTO? Contract { get; set; }
}