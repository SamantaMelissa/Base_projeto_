using estrutura_prova2_saep.Application.Service;
using estrutura_prova2_saep.Dtos.MovimentacaoDto;
using estrutura_prova2_saep.Dtos.ProdutoDto;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace estrutura_prova2_saep.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MovimentacaoController : ControllerBase
    {
        private readonly MovimentacaoService _service;

        public MovimentacaoController(MovimentacaoService service)
        {
            _service = service;
        }

        [HttpGet]
        public ActionResult<List<LerMovimentacaoDto>> Listar()
        {
            return Ok(_service.Listar());
        }

        [HttpGet("data")]
        public ActionResult<List<LerMovimentacaoDto>> ListarPorData(DateTime data)
        {
            try
            {
                return Ok(_service.ListarPorData(data));
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpGet("usuario")]
        public ActionResult<List<LerMovimentacaoDto>> ListarPorUsuario(int id)
        {
            try
            {
                return Ok(_service.ListarPorUsuario(id));
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPost]
        public ActionResult Movimentar(CriarMovimentacaoDto dto)
        {
            try
            {
                _service.movimentar(dto);
                return Ok();
            } catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
