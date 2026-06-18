using System;
using System.Collections.Generic;

namespace estrutura_prova2_saep.Models.Domains;

public partial class usuario
{
    public int id_usuario { get; set; }

    public string nome { get; set; } = null!;

    public string email { get; set; } = null!;

    public string senha { get; set; } = null!;
}
