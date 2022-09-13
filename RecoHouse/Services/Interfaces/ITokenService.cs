using RecoHouse.Dtos;

namespace RecoHouse.Services.Interfaces;
public interface ITokenService
{
    string BuildToken(string key, string issuer, UserDto user);
    bool ValidateToken(string key, string issuer, string token);
    string GetTokenValue(string configKey, string token);

}
