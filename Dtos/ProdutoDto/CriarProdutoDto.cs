using estrutura_prova2_saep.Domains;

namespace estrutura_prova2_saep.Dtos.ProdutoDto
{
    public class CriarProdutoDto
    {
        internal readonly ICollection<movimentacao> movimentacao;

        public string nome { get; set; } = null!;

        public int quantidade_estoque { get; set; }

        public decimal valor_unitario { get; set; }

        public DateOnly data_cadastro { get; set; }

        public int minimo_estoque { get; set; }

        public int maximo_estoque { get; set; }

        public int id_movimentacao { get; set; }
    }
}
