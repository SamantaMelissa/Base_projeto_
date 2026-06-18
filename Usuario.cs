using System;
using System.Collections.Generic;

namespace estrutura_prova2_saep;

public partial class Usuario
{
    public int UsuarioId { get; set; }

    public string Nome { get; set; } = null!;

    public string Cpf { get; set; } = null!;

    public string Email { get; set; } = null!;

    public byte[] Senha { get; set; } = null!;

    public int TipoUsuarioId { get; set; }

    public virtual TipoUsuario TipoUsuario { get; set; } = null!;
}
