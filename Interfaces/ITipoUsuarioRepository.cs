using estrutura_prova2_saep.Domains;

namespace estrutura_prova2_saep.Interfaces
{
    public interface ITipoUsuarioRepository
    {
        List<tipoUsuario> Listar();

        void Adicionar(tipoUsuario tipo);

        void Remover(int id);
    }
}
