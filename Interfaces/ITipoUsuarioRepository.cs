using estrutura_prova2_saep.Domains;

namespace estrutura_prova2_saep.Interfaces
{
    public interface ItipoUsuarioRepository
    {
        void adicionar(tipoUsuario tipoUsuario);
        List<tipoUsuario> listar();

    }
}
