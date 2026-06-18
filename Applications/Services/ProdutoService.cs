using estrutura_prova2_saep.Applications.Conversoes;
using estrutura_prova2_saep.Applications.Exceptions;
using estrutura_prova2_saep.DTOs.ProdutoDTO;
using estrutura_prova2_saep.Interfaces;
using estrutura_prova2_saep.Models.Domains;

namespace estrutura_prova2_saep.Applications.Services
{
    public class ProdutoService
    {
        private readonly IProdutoRepository _repository;

        public ProdutoService(IProdutoRepository repository)
        {
            _repository = repository;
        }

        public LerProdutoDto ObterPorId(int id)
        {
            produto p = _repository.ObterPorId(id);

            if(p == null)
            {
                throw new DomainException("Produto não encontrado.");
            }

            return ConverterProdutoParaDto.ConverterParaDto(p);
        }

        public async Task<LerProdutoDto> Adicionar(CriarProdutoDto pDto, int id_movimentacao)
        {
            produto p = new produto
            {
                nome = pDto.nome,
                quantidade_estoque = pDto.quantidade_estoque,
                valor_unitario = pDto.valor_unitario,
                data_cadastro = pDto.data_cadastro,
                minimo_estoque = pDto.minimo_estoque,
                maximo_estoque = pDto.maximo_estoque
            };

            _repository.Adicionar(p);
            return ConverterProdutoParaDto.ConverterParaDto(p);
        }

        public LerProdutoDto Atualizar(int id, AtualizarProdutoDto pDto)
        {
            produto pBanco = _repository.ObterPorId(id);

            if (pBanco == null)
            {
                throw new DomainException("Produto não encontrado");
            }

            pBanco.nome = pDto.nome;
            pBanco.quantidade_estoque = pDto.quantidade_estoque;
            pBanco.valor_unitario = pDto.valor_unitario;
            pBanco.data_cadastro = pDto.data_cadastro;
            pBanco.minimo_estoque = pDto.minimo_estoque;
            pBanco.maximo_estoque = pDto.maximo_estoque;
            pBanco.movimentacao = pDto.movimentacao;

            _repository.Atualizar(pBanco);
            return ConverterProdutoParaDto.ConverterParaDto(pBanco);
        }

        public void Deletar(int id)
        {
            produto p = _repository.ObterPorId(id);
            if (p == null)
            {
                throw new DomainException("Produto não encontrado.");
            }

            _repository.Deletar(id);
        }
    }
}
