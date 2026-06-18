using estrutura_prova2_saep.Domains;
using estrutura_prova2_saep.Dtos.ProdutoDto;

namespace estrutura_prova2_saep.Conversoes
{
    public class ProdutoParaDto
    {
        public static LerProdutoDto ConverterParaDto(produto produto)
        {
            return new LerProdutoDto
            {
                ProdutoID = produto.id_produto,
                Nome = produto.nome,
                Preco = produto.valor_unitario,
                
            };
        }
    }
}
