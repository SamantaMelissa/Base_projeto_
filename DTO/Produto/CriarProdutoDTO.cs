namespace estrutura_prova2_saep.DTO
{
    public class CriarProdutoDTO
    {
        public string Nome { get; set; } = string.Empty;
        public int quantidade_estoque { get; set; }
        public decimal valor_unitario { get; set; }
        //public DateTime TipoUsuario { get; set; } = string.Empty;
        public string Cargo { get; set; } = string.Empty;
    }
}
