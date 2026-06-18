using System;
using System.Collections.Generic;

namespace estrutura_prova2_saep;

public partial class LogMovimentacao
{
    public int IdLogMovimentacao { get; set; }

    public int Quantidade { get; set; }

    public int? IdMovimentacao { get; set; }

    public int? IdUsuario { get; set; }

    public DateTime DatetimeLog { get; set; }

    public virtual Movimentacao? IdMovimentacaoNavigation { get; set; }

    public virtual Usuario? IdUsuarioNavigation { get; set; }
}
