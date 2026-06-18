using System;
using System.Collections.Generic;

namespace estrutura_prova2_saep.Models;

public partial class Produto
{
    public int IdProduto { get; set; }

    public string Nome { get; set; } = null!;

    public int QuantidadeEstoque { get; set; }

    public decimal ValorUnitario { get; set; }

    public DateOnly DataCadastro { get; set; }

    public int IdEstoque { get; set; }

    public virtual Estoque IdEstoqueNavigation { get; set; } = null!;

    public virtual ICollection<Movimentacao> Movimentacao { get; set; } = new List<Movimentacao>();
}
