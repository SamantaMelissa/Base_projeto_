using System;
using System.Collections.Generic;

namespace estrutura_prova2_saep.Models;

public partial class Cargo
{
    public int IdCargo { get; set; }

    public string TipoCargo { get; set; } = null!;

    public virtual ICollection<Usuario> Usuario { get; set; } = new List<Usuario>();
}
