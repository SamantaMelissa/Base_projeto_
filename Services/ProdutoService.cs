using estrutura_prova2_saep.Domains;
using estrutura_prova2_saep.Dtos;
using estrutura_prova2_saep.Dtos.ProdutoDto;
using estrutura_prova2_saep.Interfaces;
namespace estrutura_prova2_saep.Services

{
    public class ProdutoService
    {
        private readonly IProdutoRepository _repository;

        public ProdutoService(IProdutoRepository repository)
        {
            _repository = repository;
        }


        public List<produto> listarProdutos()
        {
            List<produto> produto = _repository.listarProdutos();
            return produto;
        }


        public produto ObterPorID(int id) { 
            produto produto = _repository.listarPorId(id);
            return produto;
        }

        public void adicionar(CriarProdutoDto produtoDto, int usuarioID)
        {

            produto produto = new produto
            {
                nome = produtoDto.nome,
                valor_unitario = produtoDto.valor_unitario,
                data_cadastro = produtoDto.data_cadastro,
                maximo_estoque = produtoDto.maximo_estoque,
                minimo_estoque = produtoDto.minimo_estoque
            };


            _repository.adicionarProduto(produto);
        }

        public void atualizar(produto produto, int id)
        {

        }

        public void remover(produto produto)
        {

        }
    }
}
