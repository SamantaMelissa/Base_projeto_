using System;
using System.Collections.Generic;

namespace estrutura_prova2_saep.Domains;

public partial class log_movimentacao
{
    public int id_log { get; set; }

    public DateTime? data_alteracao { get; set; }

    public int id_movimentacao { get; set; }

    public int id_responsavel { get; set; }

    public virtual movimentacao id_movimentacaoNavigation { get; set; } = null!;

    public virtual usuario id_responsavelNavigation { get; set; } = null!;
}
