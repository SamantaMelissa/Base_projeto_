using Microsoft.Identity.Client;

namespace estrutura_prova2_saep.Dto.ProdutoDto
{
    public class CriarProdutoDto
    {
        public string nome { get; set; }
        public int quantidade_estoque {  get; set; }
        public decimal valor_unitario { get; set; }
        public DateTime data_cadastro { get; set; }
        public int minimo_estoque { get; set; }
        public int maximo_estoque { get; set; }
    }
}
