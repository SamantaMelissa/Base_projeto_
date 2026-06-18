using estrutura_prova2_saep.DTOs.usuarioDto;
using estrutura_prova2_saep.Exceptions;
using estrutura_prova2_saep.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace estrutura_prova2_saep.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuarioController : ControllerBase
    {
        private readonly UsuarioService _service;

        public UsuarioController(UsuarioService service)
        {
            _service = service;
        }

        [HttpGet]
        public ActionResult<List<LerUsuarioDto>> Listar()
        {
            List<LerUsuarioDto> usuarios = _service.Listar();
            return Ok (usuarios);
        }

        [HttpPost]
        public ActionResult Adicionar(CriarUsuarioDto usuarioDto)
        {
            try
            {
                _service.Adicionar(usuarioDto);
                return Created();
            }
            catch (DomainException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
