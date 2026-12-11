using Blog.DataAccess.Dao;
using Blog.Model.Identity;
using Blog.Model.Identity.Dto.Responses;
using Microsoft.IdentityModel.Tokens;
using Blog.AppConfig.Identity;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Blog.Model.Identity.Dto.Requests;

namespace Blog.Services.Identity;

public class JwtService : IJwtService
{
    private readonly IUserDao _userDao;
    private readonly IConfiguration _configuration;
    private readonly IHashService _hashService;

    public JwtService(IUserDao userDao, IConfiguration configuration, IHashService hashService)
    {
        _userDao = userDao;
        _configuration = configuration;
        _hashService = hashService;
    }

    public async Task<LoginResponse?> Authenticate(LoginRequest request)
    {
        if (request == null ||
            string.IsNullOrEmpty(request.Email) ||
            string.IsNullOrEmpty(request.Password)
            )
        {
            return null;
        }
        var user = await _userDao.GetByEmail(request.Email);
        if (user == null)
        {
            return null;
        }

        var requestHash = _hashService.Hash(request.Password).ToUpper();
        var userHash = user.PasswordHash.ToUpper();

        if (requestHash != userHash)
        {
            return null;
        }

        if(user.BlockedUntil > DateTime.UtcNow)
        {
            return null;
        }

        int expireSeconds;
        var token = GenerateToken(user, out expireSeconds);

        var response = new LoginResponse
        {
            Username = user.Username,
            AccessToken = token,
            ExpiresInSeconds = expireSeconds
        };

        return response;
    }


    private string GenerateToken(User user, out int expireSeconds)
    {
        var config = _configuration.GetSection("JwtOptions");

        var issuer = config.GetValue<string>("Issuer");
        var audience = config.GetValue<string>("Audience");
        var key = config.GetValue<string>("Key");
        if (key == null)
        {
            throw new InvalidOperationException("Signing key cannot be null");
        }
        var validityInMin = config.GetValue<int>("TokenValidityMins");
        var expireAt = DateTime.UtcNow.AddMinutes(validityInMin);
        expireSeconds = (int)((expireAt.Subtract(DateTime.UtcNow)).TotalSeconds);

        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString())
        };

        if (user.UserRoles != null)
        {
            foreach (var userRole in user.UserRoles)
            {
                if (userRole != null)
                {
                    var claim = new Claim(Roles.ClaimName, userRole.Role!.Name);
                    claims.Add(claim);
                }
            }
        }

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = expireAt,
            Issuer = issuer,
            Audience = audience,
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(key)),
                SecurityAlgorithms.HmacSha256Signature
            ),
        };


        var tokenHandler = new JwtSecurityTokenHandler();
        var securityToken = tokenHandler.CreateToken(tokenDescriptor);
        var accessToken = tokenHandler.WriteToken(securityToken);


        return accessToken;
    }
}
