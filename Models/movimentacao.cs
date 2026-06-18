using System;
using System.Collections.Generic;

namespace estrutura_prova2_saep.Models;

public partial class Movimentacao
{
    public int id_movimentacao { get; set; }

    public string tipo { get; set; } = null!;

    public int quantidade { get; set; }

    public int id_produto { get; set; }

    public int id_usuario { get; set; }

    public DateTime datetime_movimentacao { get; set; }

    public virtual Produto id_produtoNavigation { get; set; } = null!;

    public virtual Usuario id_usuarioNavigation { get; set; } = null!;
}
