using estrutura_prova2_saep.Applications.Services;
using estrutura_prova2_saep.DTOs.UsuarioDto;
using estrutura_prova2_saep.Exceptions;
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
            return _service.Listar();
        }

        [HttpGet("{id}")]
        public ActionResult ObterPorId(Guid id)
        {
            try
            {
                _service.ObterPorId(id);

                return StatusCode(200);
            }

            catch (DomainException ex)
            {
                return NotFound(ex.Message);
            }
        }

        public ActionResult Cadastrar(CriarUsuarioDto dto)
        {
            try
            {
                _service.Cadastrar(dto);

                return StatusCode(201);
            }

            catch (DomainException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        public ActionResult Atualizar(Guid id, CriarUsuarioDto dto)
        {
            try
            {
                _service.Atualizar(id, dto);

                return NoContent();
            }

            catch (DomainException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        public ActionResult Deletar(Guid id)
        {
            try
            {
                _service.Deletar(id);

                return NoContent();
            }

            catch (DomainException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}