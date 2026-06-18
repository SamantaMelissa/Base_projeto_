namespace estrutura_prova2_saep.DTOs.ProdutoDto
{
    public class ListarProdutoDto
    {
        public string id_produto { get; set; }
        public string nome { get; set; }
        public int quantidade_estoque { get; set; }
        public decimal valor_unitario { get; set; }
        public DateTime data_cadastro { get; set; }
        public int maximo_estoque { get; set; }
        public int minimo_estoque { get; set; }
    }
}
