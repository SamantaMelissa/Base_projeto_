using estrutura_prova2_saep.Domains;

namespace estrutura_prova2_saep.Interfaces
{
    public interface IUsuarioRepository
    {
        List<usuario> ListarUsuarios();
        usuario ObterPorNome(string nome);
        void Adicionar(usuario usuario);

        void Atualizar(usuario usuario);

        void Remover(int id);
    }
}
