using estrutura_prova2_saep.Models;

namespace estrutura_prova2_saep.Interfaces
{
    public interface IUsuarioRepository
    {
        List<Usuario> Listar();
        Usuario ObterPorId(int id);
        List<Usuario> ListarPorTipo(string tipo);
        void Adicionar(Usuario usuario);
        void Atualizar(Usuario usuario);
        void Remover(int id);
    }
}
