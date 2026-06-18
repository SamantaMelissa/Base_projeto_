using estrutura_prova2_saep.Domains;

namespace estrutura_prova2_saep.Dtos.MovimentacaoDto
{
    public class LerMovimentacaoDto
    {
        public int id_movimentacao { get; set; }

        public string tipo { get; set; } = null!;

        public int quantidade { get; set; }

        public int id_produto { get; set; }

        public DateTime datetime_movimentacao { get; set; }

        public int id_usuario { get; set; }

        public string nomeUsuario { get; set; }
    }
}
