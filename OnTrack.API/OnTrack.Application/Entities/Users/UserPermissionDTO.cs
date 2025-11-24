using System.Security.AccessControl;

namespace OnTrack.Application.Entities.Users
{
    public record UserPermissionDTO
    {
        public ResourceType Resource { get; set; }
        public bool Read { get; set; }
        public bool Create { get; set; }
        public bool Edit { get; set; }
        public bool Delete { get; set; }
    }
}
