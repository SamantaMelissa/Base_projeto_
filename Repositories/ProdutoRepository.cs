using estrutura_prova2_saep.Interfaces;
using estrutura_prova2_saep.Models.Contexts;
using estrutura_prova2_saep.Models.Domains;
using Microsoft.EntityFrameworkCore;

namespace estrutura_prova2_saep.Repositories
{
    public class ProdutoRepository : IProdutoRepository
    {
        private readonly empresaContext? _context;

        public ProdutoRepository(empresaContext? context)
        {
            _context = context;
        }

        public produto ObterPorId(int id)
        {
            produto? p = _context!.produto
                .Include(pBanco => pBanco.movimentacao)
                .FirstOrDefault(pBanco => pBanco.id_produto == id);

            return p!;
        }

        public void Adicionar(produto p)
        {
            _context!.produto.Add(p);
            _context.SaveChanges();
        }

        public void Atualizar(produto p)
        {
            produto? pBanco = _context?.produto
                .Include(p => p.movimentacao)
                .FirstOrDefault(pAux => pAux.id_produto == p.id_produto);

            if (pBanco == null)
            {
                return;
            }

            pBanco.nome = p.nome;
            pBanco.quantidade_estoque = p.quantidade_estoque;
            pBanco.valor_unitario = p.valor_unitario;
            pBanco.data_cadastro = p.data_cadastro;
            pBanco.minimo_estoque = p.minimo_estoque;
            pBanco.maximo_estoque = p.maximo_estoque;

            pBanco.movimentacao = p.movimentacao;
        }

        public void Deletar(int id)
        {
            produto? p = _context?.produto.FirstOrDefault(p => p.id_produto == id);

            if(p == null)
            {
                return;
            }

            _context?.produto.Remove(p);
            _context?.SaveChanges();
        }
    }
}
