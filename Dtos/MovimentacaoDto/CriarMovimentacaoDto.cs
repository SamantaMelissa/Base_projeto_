namespace estrutura_prova2_saep.Dtos.MovimentacaoDto
{
    public class CriarMovimentacaoDto
    {
        public string tipo { get; set; } = null!;

        public int quantidade { get; set; }

        public int id_produto { get; set; }

        public DateTime datetime_movimentacao { get; set; }

        public int id_usuario { get; set; }
    }
}
