using estrutura_prova2_saep.Domains;

namespace estrutura_prova2_saep.Interfaces
{
    public interface IUsuarioRepository
    {
        List<usuario> ListarUsuarios();
        void CadastrarUsuario(usuario usuario);
        void DeletarUsuario(int id);
        void AtualizarUsuario(int id);
    }
}
