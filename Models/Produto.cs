using System;
using System.Collections.Generic;

namespace estrutura_prova2_saep.Models;

public partial class Produto
{
    public int IdProduto { get; set; }

    public string Nome { get; set; } = null!;

    public int QuantidadeEstoque { get; set; }

    public decimal ValorUnitario { get; set; }

    public DateTime DataCadastro { get; set; }

    public int MinimoEstoque { get; set; }

    public int MaximoEstoque { get; set; }

    public virtual ICollection<Movimentacao> Movimentacao { get; set; } = new List<Movimentacao>();
}
