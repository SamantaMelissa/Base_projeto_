using estrutura_prova2_saep.Application.Services;
using estrutura_prova2_saep.DTO.LoginDto;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace estrutura_prova2_saep.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AutenticarController : ControllerBase
    {
        private readonly Autenticar _autenticar;
        
        public AutenticarController(Autenticar autenticar)
        {
            _autenticar = autenticar;   
        }

        [HttpPost("login")]
        public ActionResult Login(LoginDto dto)
        {
            try
            {
                var token = _autenticar.LoginRequest(dto);
                return Ok(token);
            }
            catch (Exception ex) {
                return BadRequest(ex.Message);
            }
        }
    }
}
