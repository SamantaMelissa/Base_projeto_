namespace estrutura_prova2_saep.DTOs.MovimentacaoDTO
{
    public class CriarMovimentacaoDto
    {
        public string tipo { get; set; }
        public int quantidade { get; set; }
        public int id_produto { get; set; }
        public DateTime datetime_movimentacao { get; set; }
    }
}
