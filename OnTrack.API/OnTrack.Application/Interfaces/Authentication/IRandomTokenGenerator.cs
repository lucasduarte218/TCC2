namespace OnTrack.Application.Interfaces.Authentication;

public interface IRandomTokenGenerator
{
    string GenerateToken();
}