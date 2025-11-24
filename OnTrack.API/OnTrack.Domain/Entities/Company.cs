using OnTrack.Domain.Common;
using OnTrack.Domain.ValueObjects;

namespace OnTrack.Domain.Entities
{
    public class Company : AuditableEntityBase
    {
        public long CompanyId { get; set; }
        required public string Name { get; set; }
        public string? Cnpj { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? SocialMedia { get; set; }
        public string? PixKey { get; set; }
        public Address? Address { get; set; }
        public Contract Contract { get; set; }
    }
}
