using estrutura_prova2_saep.Domains;

namespace estrutura_prova2_saep.Interfaces
{
    public interface IUsuarioRepository
    {
        List<usuario> listar();
        usuario listarPorID(int id);
        void adicionar(usuario usuario);
        void atualizar(usuario usuario);
        void deletar(int id);
    }
}
