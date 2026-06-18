using estrutura_prova2_saep.Models.Domains;

namespace estrutura_prova2_saep.DTOs.MovimentacaoDTO
{
    public class LerMovimentacaoDto
    {
        public int id_movimentacao { get; set; }

        public string tipo { get; set; } = null!;

        public int quantidade { get; set; }

        public int id_produto { get; set; }

        public DateTime datetime_movimentacao { get; set; }

        public virtual produto id_produtoNavigation { get; set; } = null!;
    }
}
