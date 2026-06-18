using System;
using System.Collections.Generic;

namespace estrutura_prova2_saep.Domains;

public partial class Usuario
{
    public Guid UsuarioID { get; set; }

    public string Nome { get; set; } = null!;

    public string? Email { get; set; }

    public byte[]? Senha { get; set; }

    public Guid TipoUsuarioID { get; set; }

    public virtual TipoUsuario TipoUsuario { get; set; } = null!;

    public virtual ICollection<movimentacao> movimentacao { get; set; } = new List<movimentacao>();
}
