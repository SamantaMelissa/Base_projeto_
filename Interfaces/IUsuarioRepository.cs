using estrutura_prova2_saep.Context;

namespace estrutura_prova2_saep.Interfaces
{
    public interface IUsuarioRepository
    {
        List<usuario> Listar();

        usuario BuscarPorId(int id);

        usuario? ObterPorNome(string nome);

        void Adicionar(usuario usuario);

        void Atualizar(usuario usuario);
    }
}
