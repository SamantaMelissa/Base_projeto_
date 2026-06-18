using System;
using System.Collections.Generic;

namespace estrutura_prova2_saep.Models;

public partial class Usuario
{
    public int IdUsuario { get; set; }

    public string Nome { get; set; } = null!;

    public string Senha { get; set; } = null!;

    public string Nif { get; set; } = null!;

    public bool? StatusUsuario { get; set; }

    public string TipoUsuario { get; set; } = null!;

    public string Cargo { get; set; } = null!;

    public virtual ICollection<Movimentacao> Movimentacao { get; set; } = new List<Movimentacao>();
}
