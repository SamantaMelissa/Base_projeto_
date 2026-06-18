using System;
using System.Collections.Generic;

namespace estrutura_prova2_saep.Models;

public partial class TipoUsuario
{
    public int IdTipoUsuario { get; set; }

    public string NomeTipoUsuario { get; set; } = null!;

    public virtual ICollection<Usuario> Usuario { get; set; } = new List<Usuario>();
}
