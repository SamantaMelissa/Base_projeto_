using System;
using System.Collections.Generic;

namespace estrutura_prova2_saep;

public partial class Movimentacao
{
    public int IdMovimentacao { get; set; }

    public string Tipo { get; set; } = null!;

    public int Quantidade { get; set; }

    public int IdProduto { get; set; }

    public DateTime DatetimeMovimentacao { get; set; }

    public virtual Produto IdProdutoNavigation { get; set; } = null!;

    public virtual ICollection<LogMovimentacao> LogMovimentacaos { get; set; } = new List<LogMovimentacao>();
}
