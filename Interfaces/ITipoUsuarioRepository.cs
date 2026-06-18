using estrutura_prova2_saep.Domains;

namespace estrutura_prova2_saep.Interfaces
{
    public interface ITipoUsuarioRepository
    {
        List<tipo_usuario> Listar();
        void Adicionar(tipo_usuario tipoUsuario);
    }
}
