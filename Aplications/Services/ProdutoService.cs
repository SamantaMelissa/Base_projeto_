using estrutura_prova2_saep.Domains;
using estrutura_prova2_saep.Dto.ProdutoDto;
using estrutura_prova2_saep.Interfaces;
using System.Runtime.CompilerServices;

namespace estrutura_prova2_saep.Aplications.Services
{
    public class ProdutoService
    {
        private readonly IProdutoRepository _repository;

        public ProdutoService (IProdutoRepository repository)
        {
            _repository = repository;
        }

        private static ListarProdutoDto LerDto(produto p)
        {
            ListarProdutoDto lerProduto = new ListarProdutoDto
            {
                id_produto = p.id_produto,
                nome = p.nome,
                quantidade_estoque = p.quantidade_estoque,
                valor_unitario = p.valor_unitario,
                data_cadastro = p.data_cadastro,
                minimo_estoque = p.minimo_estoque,
                maximo_estoque = p.maximo_estoque
            };
            return lerProduto;
        }

        public List<ListarProdutoDto> Listar()
        {
            List<produto> produto = _repository.ListarProduto();

            List<ListarProdutoDto> produtoDto = produto.Select(p => new ListarProdutoDto
            {
                id_produto = p.id_produto,
                nome = p.nome,
                quantidade_estoque = p.quantidade_estoque,
                valor_unitario = p.valor_unitario,
                data_cadastro = p.data_cadastro,
                minimo_estoque = p.minimo_estoque,
                maximo_estoque = p.maximo_estoque
            }).ToList();

            return produtoDto;
        }

        public ListarProdutoDto Adicionar(CriarProdutoDto p)
        {
            produto Produto = new produto
            {
                nome = p.nome,
                quantidade_estoque = p.quantidade_estoque,
                valor_unitario = p.valor_unitario,
                data_cadastro = p.data_cadastro,
                minimo_estoque = p.minimo_estoque,
                maximo_estoque = p.maximo_estoque
            };
            _repository.Adicionar(Produto);
            return LerDto(Produto);
        }

        public ListarProdutoDto Atualizar(int id, CriarProdutoDto p)
        {
            produto? ProdutoBanco = _repository.ObterPorId(id);

                ProdutoBanco.nome = p.nome;
                ProdutoBanco.quantidade_estoque = p.quantidade_estoque;
                ProdutoBanco.valor_unitario = p.valor_unitario;
                ProdutoBanco.data_cadastro = p.data_cadastro;
                ProdutoBanco.minimo_estoque = p.minimo_estoque;
                ProdutoBanco.maximo_estoque = p.maximo_estoque;

            _repository.Atualizar(ProdutoBanco);
            return LerDto(ProdutoBanco);
        }

        public void Remover(int id)
        {
            produto? ProdutoBanco = _repository.ObterPorId(id);

            if(ProdutoBanco.quantidade_estoque <= ProdutoBanco.minimo_estoque)
            {
                _repository.Remover(id);
            }


        }
    }
}
