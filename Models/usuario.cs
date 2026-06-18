using System;
using System.Collections.Generic;

namespace estrutura_prova2_saep.Models;

public partial class Usuario
{
    public int id_usuario { get; set; }

    public string tipo_usuario { get; set; } = null!;

    public string nome_usuario { get; set; } = null!;

    public virtual ICollection<Movimentacao> movimentacaos { get; set; } = new List<Movimentacao>();
}
