using estrutura_prova2_saep.Application.Service;
using estrutura_prova2_saep.Dtos.ProdutoDto;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace estrutura_prova2_saep.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProdutoController : ControllerBase
    {
        private readonly ProdutoService _service;

        public ProdutoController(ProdutoService service)
        {
            _service = service;
        }

        [HttpGet]
        public ActionResult<List<LerProdutoDto>> Listar()
        {
            try
            {
                return Ok(_service.Listar());
            }catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }
        [HttpGet("/nome")]
        public ActionResult<List<LerProdutoDto>> ListarPorNome(string nome)
        {
            try
            {
                return Ok(_service.ListarPorNome(nome));
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }
        [HttpGet("/data")]
        public ActionResult<List<LerProdutoDto>> ListarPorData(DateOnly data)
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

        [HttpPost]
        public ActionResult Adicionar(CriarProdutoDto criarProduto)
        {
            try
            {
                _service.Adicionar(criarProduto);
                return Created();
            }catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public ActionResult Atualizar(int idProduto,CriarProdutoDto criarProduto)
        {
            try
            {
                _service.Atualizar(idProduto,criarProduto);
                return Created();
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public ActionResult Deletar(int idProduto, int idUsuario)
        {
            try
            {
                _service.Deletar(idProduto,idUsuario);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
