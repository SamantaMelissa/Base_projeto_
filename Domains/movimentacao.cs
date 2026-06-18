using System;
using System.Collections.Generic;

namespace estrutura_prova2_saep.Domains;

public partial class movimentacao
{
    public Guid id_movimentacao { get; set; }

    public int quantidade { get; set; }

    public DateTime datetime_movimentacao { get; set; }

    public Guid usuario_responsavelID { get; set; }

    public Guid tipo_movimentacaoID { get; set; }

    public Guid produto_ID { get; set; }

    public virtual produto produto { get; set; } = null!;

    public virtual TipoMovimentacao tipo_movimentacao { get; set; } = null!;

    public virtual Usuario usuario_responsavel { get; set; } = null!;
}
