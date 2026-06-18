using estrutura_prova2_saep.Aplications.Services;
using estrutura_prova2_saep.Dto.ProdutoDto;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace estrutura_prova2_saep.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProdutoController : ControllerBase
    {
        private readonly ProdutoService _Service;

        public ProdutoController(ProdutoService service)
        {
            _Service = service;
        }
        [HttpGet]
        
        public ActionResult<List<ListarProdutoDto>> ListarProduto()
        {
            List<ListarProdutoDto> produto = _Service.Listar();
            return Ok(produto);
        }

        [HttpPost]
        public ActionResult<ListarProdutoDto> Adicionar(CriarProdutoDto criarProdutoDto)
        {
            try
            {
                ListarProdutoDto produtos = _Service.Adicionar(criarProdutoDto);
                return StatusCode(201, produtos);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPut("{id}")]
        public ActionResult<ListarProdutoDto> Atualizar(int id, CriarProdutoDto atualizarProduto)
        {
            try
            {
                ListarProdutoDto produto = _Service.Atualizar(id, atualizarProduto);
                return StatusCode(200, produto);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public ActionResult<ListarProdutoDto> Remover(int id)
        {
            try
            {
                _Service.Remover(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
