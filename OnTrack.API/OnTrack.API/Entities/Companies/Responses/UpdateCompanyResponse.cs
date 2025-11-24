using OnTrack.API.Entities.Contracts;
using OnTrack.Domain.ValueObjects;

namespace OnTrack.API.Entities.Companies.Responses;

public class UpdateCompanyResponse
{
    public string? Name { get; set; }
    public string? Cnpj { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? SocialMedia { get; set; }
    public string? PixKey { get; set; }
    public Address? Address { get; set; }
    public CreateContractResponse? Contract { get; set; }
}