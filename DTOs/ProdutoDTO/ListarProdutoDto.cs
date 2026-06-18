namespace estrutura_prova2_saep.DTOs.ProdutoDTO
{
    public class ListarProdutoDto
    {
        public int id_produto { get; set; }

        public string Nome { get; set; } = string.Empty;

        public int QuantidadeEstoque { get; set; }

        public decimal ValorUnitario { get; set; }

        public int MinimoEstoque { get; set; }

        public int MaximoEstoque { get; set; }
    }
}
