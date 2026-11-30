using WawelCinema.Models;

namespace WawelCinema.Interfaces;

public interface ITokenService {
    string CreateToken(CinemaUser user);
}