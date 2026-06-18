using estrutura_prova2_saep.Context;
using estrutura_prova2_saep.DTOs.ProdutoDTO;
using estrutura_prova2_saep.Exceptions;
using estrutura_prova2_saep.Interfaces;

namespace estrutura_prova2_saep.Services
{
    public class ProdutoService
    {
        private readonly IProdutoRepository _produtoRepository;

        public ProdutoService(IProdutoRepository produtoRepository)
        {
            _produtoRepository = produtoRepository;
        }

        private static ListarProdutoDto ListarDto(produto produto)
        {
            ListarProdutoDto lerProduto = new ListarProdutoDto
            {
                id_produto = produto.id_produto,
                Nome = produto.nome,
                QuantidadeEstoque = produto.quantidade_estoque,
                ValorUnitario = produto.valor_unitario,
                MinimoEstoque = produto.minimo_estoque,
                MaximoEstoque = produto.maximo_estoque,
            };

            return lerProduto;
        }

        public static ListarProdutoDto ConverterParaDto(produto produto)
        {
            return new ListarProdutoDto
            {
                id_produto = produto.id_produto,
                Nome = produto.nome,
                QuantidadeEstoque = produto.quantidade_estoque,
                ValorUnitario = produto.valor_unitario,
                MinimoEstoque = produto.minimo_estoque,
                MaximoEstoque = produto.maximo_estoque,
            };
        }

        public List<ListarProdutoDto> Listar()
        {
            List<produto> produtos = _produtoRepository.Listar();

            return produtos.Select(produto => ConverterParaDto(produto)).ToList();
        }

        public ListarProdutoDto BuscarPorId(int produtoId)
        {
            produto produto = (produto)_produtoRepository.BuscarPorId(produtoId);

            if (produto == null)
            {
                throw new DomainException("Produto não encontrado.");
            }

            return ConverterParaDto(produto);
        }

        public ListarProdutoDto ObterPorEmail(string nome)
        {
            produto? produto = _produtoRepository.ObterPorNome(nome);

            if (produto == null)
            {
                throw new Exception("Produto não existe.");
            }

            return ListarDto(produto);
        }

        public void Adicionar(CriarProdutoDto dto)
        {
            produto produtoDto = new produto
            {
                nome = dto.Nome,
                quantidade_estoque = dto.QuantidadeEstoque,
                valor_unitario = dto.ValorUnitario,
                minimo_estoque = dto.MinimoEstoque,
                maximo_estoque = dto.MaximoEstoque,
            };

            _produtoRepository.Adicionar(produtoDto);
        }

        public void Atualizar(int id, CriarProdutoDto dto)
        {
            produto produtoBanco = (produto)_produtoRepository.BuscarPorId(id);

            if (produtoBanco == null)
            {
                throw new DomainException("Usuário não encontrado.");
            }

            produtoBanco.nome = dto.Nome;
            produtoBanco.quantidade_estoque = dto.QuantidadeEstoque;
            produtoBanco.valor_unitario = dto.ValorUnitario;
            produtoBanco.minimo_estoque = dto.MinimoEstoque;
            produtoBanco.maximo_estoque = dto.MaximoEstoque;

            _produtoRepository.Atualizar(produtoBanco);
        }
    }
}
