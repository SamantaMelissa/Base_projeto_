using estrutura_prova2_saep.Domains;
using estrutura_prova2_saep.Dtos.ProdutoDto;
using estrutura_prova2_saep.Interfaces;

namespace estrutura_prova2_saep.Application.Service
{
    public class ProdutoService
    {
        private readonly IProdutoRepository _repository;

        public ProdutoService(IProdutoRepository repository)
        {
            _repository = repository;
        }

        public List<LerProdutoDto> Listar()
        {
            return _repository.Listar().Select(p => new LerProdutoDto {
                id_produto = p.id_produto,
                data_cadastro = p.data_cadastro,
                maximo_estoque = p.minimo_estoque,
                minimo_estoque = p.maximo_estoque,
                nome = p.nome,
                quantidade_estoque = p.quantidade_estoque,
                valor_unitario = p.valor_unitario,
            }).ToList();
        }

        public List<LerProdutoDto> ListarPorNome(string nome)
        {
            return _repository.ListarPorNome(nome).Select(p => new LerProdutoDto
            {
                id_produto = p.id_produto,
                data_cadastro = p.data_cadastro,
                maximo_estoque = p.minimo_estoque,
                minimo_estoque = p.maximo_estoque,
                nome = p.nome,
                quantidade_estoque = p.quantidade_estoque,
                valor_unitario = p.valor_unitario,
            }).ToList();
        }

        public List<LerProdutoDto> ListarPorData(DateOnly data)
        {
            return _repository.ListarPorData(data).Select(p => new LerProdutoDto
            {
                id_produto = p.id_produto,
                data_cadastro = p.data_cadastro,
                maximo_estoque = p.minimo_estoque,
                minimo_estoque = p.maximo_estoque,
                nome = p.nome,
                quantidade_estoque = p.quantidade_estoque,
                valor_unitario = p.valor_unitario,
            }).ToList();
        }

        public void Adicionar(CriarProdutoDto dto)
        {
            produto produto = new produto
            {
                data_cadastro = dto.data_cadastro,
                minimo_estoque = dto.minimo_estoque,
                maximo_estoque = dto.maximo_estoque,
                valor_unitario = dto.valor_unitario,
                nome = dto.nome,
                quantidade_estoque = dto.quantidade_estoque
            };

            _repository.Adicionar(produto);
        }

        public void Atualizar(int id ,CriarProdutoDto dto)
        {
            produto produtoBanco = _repository.ObterPorId(id);

            if(produtoBanco == null )
            {
                throw new Exception("Produto não encontrado.");
            }

            produtoBanco.nome = dto.nome;
            produtoBanco.valor_unitario=dto.valor_unitario;
            produtoBanco.data_cadastro=dto.data_cadastro;
            produtoBanco.valor_unitario = dto.valor_unitario;
            produtoBanco.maximo_estoque=dto.maximo_estoque;
            produtoBanco.minimo_estoque = dto.minimo_estoque;

            _repository.Atualizar(produtoBanco);
        }

        public void Deletar(int idProduto, int idUsuario)
        {
            produto produtoBanco = _repository.ObterPorId(idProduto);

            if(!_repository.UsuarioAutorizado(idUsuario))
            {
                throw new Exception("Usuario não autorizado.");
            }

            if (produtoBanco == null)
            {
                throw new Exception("Produto não encontrado.");
            }

            _repository.Deletar(idProduto);
        }
    }
}
