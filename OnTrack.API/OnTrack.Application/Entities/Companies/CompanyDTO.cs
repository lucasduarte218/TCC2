using OnTrack.Application.Entities.Address;

namespace OnTrack.Application.Entities.Companies
{
    public class CompanyDTO
    {
        public long CompanyId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Cnpj { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? SocialMedia { get; set; }
        public AddressDTO? Address { get; set; }
    }
}
