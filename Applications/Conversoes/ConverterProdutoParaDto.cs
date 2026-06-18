using estrutura_prova2_saep.DTOs.ProdutoDTO;
using estrutura_prova2_saep.Models.Domains;

namespace estrutura_prova2_saep.Applications.Conversoes
{
    public class ConverterProdutoParaDto
    {
        public static LerProdutoDto ConverterParaDto(produto p)
        {
            return new LerProdutoDto()
            {
                id_produto = p.id_produto,
                nome = p.nome,
                quantidade_estoque = p.quantidade_estoque,
                valor_unitario = p.valor_unitario,
                data_cadastro = p.data_cadastro,
                minimo_estoque = p.minimo_estoque,
                maximo_estoque = p.maximo_estoque,
                movimentacao = p.movimentacao,
            };
        }
    }
}
