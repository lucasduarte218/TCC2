using OnTrack.Domain.Enums;

namespace OnTrack.Application.Entities.Users
{
    public record UserPositionDTO
    {
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
        public UserPositionStatus Status { get; set; }
        public string Username { get; set; }
        public DateTimeOffset? Date { get; set; }
    }
}
