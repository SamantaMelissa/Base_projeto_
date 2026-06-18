namespace estrutura_prova2_saep.Interfaces
{
    public interface IUsuarioRepository
    {
        List<Usuario> Listar();

        bool TipoUsuarioExiste(int tipoUsuarioId);

        void Adicionar (Usuario usuario);

   
    }
}
