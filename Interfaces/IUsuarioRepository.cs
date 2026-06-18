using estrutura_prova2_saep.Domains;

namespace estrutura_prova2_saep.Interfaces
{
    public interface IUsuarioRepository
    {
        List<Usuario> Listar();
        Usuario ObterPorId(Guid id);
        void Cadastrar(Usuario usuario);
        void Atualizar(Guid id, Usuario usuario);
        void Deletar(Guid id);
    }
}
