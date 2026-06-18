namespace estrutura_prova2_saep.DTOs.ProdutoDTO
{
    public class CriarProdutoDto
    {
        public string Nome { get; set; } = string.Empty;

        public int QuantidadeEstoque { get; set; }

        public int ValorUnitario { get; set; }

        public int MinimoEstoque { get; set; }

        public int MaximoEstoque { get; set; }
    }
}
