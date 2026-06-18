using System;
using System.Collections.Generic;

namespace estrutura_prova2_saep.Models;

public partial class Estoque
{
    public int IdEstoque { get; set; }

    public int MinimoEstoque { get; set; }

    public int MaximoEstoque { get; set; }

    public virtual ICollection<Produto> Produto { get; set; } = new List<Produto>();
}
