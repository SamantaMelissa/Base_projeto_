using System;
using System.Collections.Generic;

namespace estrutura_prova2_saep.Models;

public partial class Usuario
{
    public int IdUsuario { get; set; }

    public string Nome { get; set; } = null!;

    public string Email { get; set; } = null!;

    public byte[] Senha { get; set; } = null!;

    public int IdTipoUsuario { get; set; }

    public virtual TipoUsuario IdTipoUsuarioNavigation { get; set; } = null!;
}
