using OnTrack.API.Entities.Contracts;
using OnTrack.Domain.ValueObjects;
using System.ComponentModel.DataAnnotations;

namespace OnTrack.API.Entities.Companies.Requests;

public class CreateCompanyRequest
{
    [Required, MaxLength(140)]
    public required string Name { get; set; }
    public string? Cnpj { get; set; }
    [MaxLength(20), RegularExpression(@"^\d+$", ErrorMessage = "O campo deve conter apenas números.")]
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? SocialMedia { get; set; }
    public string? PixKey { get; set; }
    public Address? Address { get; set; }
    [Required]
    public required CreateContractRequest Contract { get; set; }
}