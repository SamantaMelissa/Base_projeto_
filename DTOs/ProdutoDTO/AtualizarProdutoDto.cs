using estrutura_prova2_saep.Models.Domains;

namespace estrutura_prova2_saep.DTOs.ProdutoDTO
{
    public class AtualizarProdutoDto
    {
        public int id_produto { get; set; }

        public string nome { get; set; } = null!;

        public int quantidade_estoque { get; set; }

        public decimal valor_unitario { get; set; }

        public DateOnly data_cadastro { get; set; }

        public int minimo_estoque { get; set; }

        public int maximo_estoque { get; set; }

        public virtual ICollection<movimentacao> movimentacao { get; set; } = new List<movimentacao>();
    }
}
