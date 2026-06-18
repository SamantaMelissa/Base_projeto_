using System;
using System.Collections.Generic;

namespace estrutura_prova2_saep.Context;

public partial class usuario
{
    public int id_usuario { get; set; }

    public string nome { get; set; } = null!;

    public string tipo { get; set; } = null!;
}
