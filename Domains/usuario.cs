using System;
using System.Collections.Generic;

namespace estrutura_prova2_saep.Domains;

public partial class usuario
{
    public int id_usuario { get; set; }

    public string nome { get; set; } = null!;

    public string senha { get; set; } = null!;

    public int id_tipoUsuario { get; set; }

    public virtual tipoUsuario id_tipoUsuarioNavigation { get; set; } = null!;

    public virtual ICollection<movimentacao> movimentacao { get; set; } = new List<movimentacao>();
}
