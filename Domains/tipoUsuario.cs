using System;
using System.Collections.Generic;

namespace estrutura_prova2_saep.Domains;

public partial class tipoUsuario
{
    public int id_tipoUsuario { get; set; }

    public string nomeTipo { get; set; } = null!;

    public virtual ICollection<usuario> usuario { get; set; } = new List<usuario>();
}
