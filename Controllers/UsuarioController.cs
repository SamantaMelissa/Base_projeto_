using estrutura_prova2_saep.Application.Services;
using estrutura_prova2_saep.DTO.UsuarioDto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace estrutura_prova2_saep.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuarioController : ControllerBase
    {
        private readonly UsuarioService _usuarioService;

        public UsuarioController(UsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }

        [HttpGet]
        [Authorize]
        public ActionResult<List<VerUsuarioDto>> ListarUsuarios()
        {
            List<VerUsuarioDto> usuarios = _usuarioService.Listar();
            return Ok(usuarios);
        }

        [HttpPost]
        [Authorize]
        public ActionResult<VerUsuarioDto> Cadastrar(CriarUsuarioDto usuario)
        {
            try
            {
                _usuarioService.Cadastrar(usuario);
                return StatusCode(202, usuario);
            }
            catch(Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete]
        [Authorize(Roles = "administrador")]
        public ActionResult Delete(int id)
        {
            try
            {
                _usuarioService.Deletar(id);
                return NoContent();
            }catch (Exception ex)
            {
                return NotFound("Usuário não encontrado");
            }
        }
    }
}
