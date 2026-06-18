using System;
using System.Collections.Generic;

namespace estrutura_prova2_saep;

public partial class Usuario
{
    public int IdUsuario { get; set; }

    public string Nome { get; set; } = null!;

    public string TipoUsario { get; set; } = null!;

    public virtual ICollection<LogMovimentacao> LogMovimentacaos { get; set; } = new List<LogMovimentacao>();
}
