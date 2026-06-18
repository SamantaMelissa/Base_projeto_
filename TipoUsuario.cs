using System;
using System.Collections.Generic;

namespace estrutura_prova2_saep;

public partial class TipoUsuario
{
    public int TipoUsuarioId { get; set; }

    public string NomeTipo { get; set; } = null!;

    public virtual ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();
}
