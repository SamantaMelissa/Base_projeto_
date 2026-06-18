using System;
using System.Collections.Generic;

namespace estrutura_prova2_saep.Models;

public partial class Produto
{
    public int id_produto { get; set; }

    public string nome { get; set; } = null!;

    public int quantidade_estoque { get; set; }

    public decimal valor_unitario { get; set; }

    public DateOnly data_cadastro { get; set; }

    public int minimo_estoque { get; set; }

    public int maximo_estoque { get; set; }

    public virtual ICollection<Movimentacao> movimentacaos { get; set; } = new List<Movimentacao>();
}
