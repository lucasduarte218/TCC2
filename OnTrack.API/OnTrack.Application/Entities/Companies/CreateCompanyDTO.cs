using OnTrack.Application.Entities.Address;
using OnTrack.Application.Entities.Contracts;

namespace OnTrack.Application.Entities.Companies;

public class CreateCompanyDTO
{
    public required string Name { get; set; }
    public string? Cnpj { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? SocialMedia { get; set; }
    public string? PixKey { get; set; }
    public AddressDTO? Address { get; set; }
    public required CreateContractDTO Contract { get; set; }
}