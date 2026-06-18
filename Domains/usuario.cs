using System;
using System.Collections.Generic;

namespace estrutura_prova2_saep.Domains;

public partial class usuario
{
    public int id_usuario { get; set; }

    public string nome { get; set; } = null!;

    public string email { get; set; } = null!;

    public string senha { get; set; } = null!;

    public string? tipo_usuario { get; set; }

    public virtual ICollection<movimentacao> movimentacao { get; set; } = new List<movimentacao>();
}
