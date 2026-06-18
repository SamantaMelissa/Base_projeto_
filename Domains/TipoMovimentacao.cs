using System;
using System.Collections.Generic;

namespace estrutura_prova2_saep.Domains;

public partial class TipoMovimentacao
{
    public Guid TipoMovimentacaoID { get; set; }

    public string NomeTipo { get; set; } = null!;

    public virtual ICollection<movimentacao> movimentacao { get; set; } = new List<movimentacao>();
}
