using OnTrack.Application.Entities.Address;
using OnTrack.Application.Entities.Users;
using OnTrack.Domain.Enums;

namespace OnTrack.Application.Entities.Person
{
    public record PersonDTO
    {
        public long? Id { get; set; }
        public string? Name { get; set; }
        public string? Cpf { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public PersonType? Type { get; set; }
        public AddressDTO? Address { get; set; }
        public string? Username { get; set; }
        public List<UserPermissionDTO?>? Permissions { get; set; }
        public UserPositionDTO? Position { get; set; }
    }
}
