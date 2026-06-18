using estrutura_prova2_saep.Models;

namespace estrutura_prova2_saep.Interfaces
{
    public interface IUsuarioRepository 
    {

        public List<Usuario> Listar();

        public Usuario BuscarPorId(int id);
        public Usuario BuscarPorNome(string nome);
        public Usuario BuscarPorCargo(string cargo);

        public void Adicionar(Usuario usuario);
        public void Atualizar(int usuarioId, Usuario usuario);
        public void Remover(int usuarioId);


    }
}
