using estrutura_prova2_saep.Models;

namespace estrutura_prova2_saep.Interfaces
{
    public interface IUsuarioRepository
    {
        public List<Usuario> Listar();
        void Adicionar(Usuario usuario);
    }
}
