using estrutura_prova2_saep.Models;
using estrutura_prova2_saep.Exceptions;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.IdentityModel.Tokens;
using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace estrutura_prova2_saep.Applications.Autentificacao
{
    public class GeradorTokenJwt
    {
        private readonly IConfiguration _config;

        public GeradorTokenJwt(IConfiguration config)
        {
            _config = config;
        }

        public string GerarToken(Usuario usuario)
        {
            var chave = _config["Jwt:key"]!;

            var issuer = _config["Jwt:Issuer"]!;

            var audience = _config["Jwt:Audience"]!;

            

            var keyBytes = Encoding.UTF8.GetBytes(chave);

            if (keyBytes.Length < 32)
            {
                throw new DomainException("Jwt: key precisa ter pelo menos 32 caracteres pai");
            }

            var securityKey = new SymmetricSecurityKey(keyBytes);

            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                 new Claim(ClaimTypes.NameIdentifier, usuario.IdUsuario.ToString()),

                 new Claim(ClaimTypes.Name, usuario.Nome), 

                 new Claim(ClaimTypes.Email, usuario.Nif) 
            };


            var token = new JwtSecurityToken(
            issuer: issuer,                                     
            audience: audience,                                 
            claims: claims,                                     
             
            signingCredentials: credentials                     
        );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    };
}


