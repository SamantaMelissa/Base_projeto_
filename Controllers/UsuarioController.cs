using estrutura_prova2_saep.Applications.Services;
using estrutura_prova2_saep.DTO.Usuario;
using estrutura_prova2_saep.Exceptions;
using estrutura_prova2_saep.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace estrutura_prova2_saep.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuarioController : ControllerBase
    {

        private readonly UsuarioService _service;

        public UsuarioController(UsuarioService service) => _service = service;

        [HttpGet]
        public ActionResult<List<LerUsuarioDTO>> Listar()
        {
            try
            {
                List<LerUsuarioDTO> listar =  _service.Listar();
                return Ok(listar);
            }

            catch(DomainException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpGet("nome")]

        public ActionResult<LerUsuarioDTO> BuscarPorNome(string nome)
        {
            try
            {
                LerUsuarioDTO ler = _service.BuscarPorNome(nome);
                return Ok(ler);
            }

            catch(DomainException ex)
            {
                return NotFound(ex.Message);  
            }
        }
        [HttpGet("nif")]

        public ActionResult<LerUsuarioDTO> BuscarPorId(int id)
        {
            try
            {
                LerUsuarioDTO ler = _service.BuscarPorId(id);
                return Ok(ler);
            }

            catch (DomainException ex)
            {
                return NotFound(ex.Message);
            }
        }


        [HttpPost]
        public ActionResult<LerUsuarioDTO> Adicionar(CriarUsuarioDTO usuarioDTO)
        {
            try
            {
                
                LerUsuarioDTO usuarioCadastro = _service.Adicionar(usuarioDTO);
                return Ok(usuarioCadastro);
            }

            catch (DomainException ex)
            {
                return NotFound(ex.Message); 
            }
        }
    }
}
