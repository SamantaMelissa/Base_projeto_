using System;
using System.Collections.Generic;

namespace estrutura_prova2_saep.Domains;

public partial class usuario
{
    public int id_usuario { get; set; }

    public string? nome { get; set; }

    public string? email { get; set; }

    public string? senha { get; set; }

    public int id_tipo_do_usuario { get; set; }

    public virtual tipoUsuario id_tipo_do_usuarioNavigation { get; set; } = null!;

    public virtual ICollection<log_movimentacao> log_movimentacao { get; set; } = new List<log_movimentacao>();

    public virtual ICollection<movimentacao> movimentacao { get; set; } = new List<movimentacao>();
}
