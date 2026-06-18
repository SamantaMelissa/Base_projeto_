using System;
using System.Collections.Generic;

namespace estrutura_prova2_saep.Domains;

public partial class movimentacao
{
    public int id_movimentacao { get; set; }

    public string tipo { get; set; } = null!;

    public int quantidade { get; set; }

    public int id_produto { get; set; }

    public int id_responsavel { get; set; }

    public DateTime datetime_movimentacao { get; set; }

    public virtual produto id_produtoNavigation { get; set; } = null!;

    public virtual usuario id_responsavelNavigation { get; set; } = null!;

    public virtual ICollection<log_movimentacao> log_movimentacao { get; set; } = new List<log_movimentacao>();
}
