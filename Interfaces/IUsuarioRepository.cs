using estrutura_prova2_saep.Domains;

namespace estrutura_prova2_saep.Interfaces
{
    public interface IUsuarioRepository
    {
        public void Adicionar(usuario usuario);
        public bool TipoUsuarioExiste(int id);
    }
}
