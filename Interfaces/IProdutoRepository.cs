using estrutura_prova2_saep.Domains;
using Microsoft.EntityFrameworkCore;

namespace estrutura_prova2_saep.Interfaces
{
    public interface IProdutoRepository
    {
        public List<produto> Listar();

        public List<produto> ListarPorNome(string nome);

        public List<produto> ListarPorData(DateOnly data);

        public produto ObterPorId(int id);

        public bool UsuarioAutorizado(int id);

        public void Adicionar(produto produto);

        public void Deletar(int id);

        public void Atualizar(produto produto);
    }
}
