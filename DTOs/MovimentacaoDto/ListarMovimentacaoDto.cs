namespace estrutura_prova2_saep.DTOs.MovimentacaoDto
{
    public class ListarMovimentacaoDto
    {
        public int id_movimentacao { get; set; }
        public string tipo { get; set; }
        public int quantidade { get; set; }
        public int id_usuario { get; set; }
        public int id_produto { get; set; }
        public DateTime data_movimentacao { get; set; }
    }
}
