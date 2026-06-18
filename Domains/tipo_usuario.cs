using System;
using System.Collections.Generic;

namespace estrutura_prova2_saep.Domains;

public partial class tipo_usuario
{
    public int id_tipo_usuario { get; set; }

    public string nome_tipo_usuario { get; set; } = null!;

    public virtual ICollection<usuario> usuario { get; set; } = new List<usuario>();
}
