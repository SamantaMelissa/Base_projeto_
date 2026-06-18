using estrutura_prova2_saep.Domains;

namespace estrutura_prova2_saep.Interfaces
{
    public interface IUsuarioRepository
    {
        List<usuario> Listar();

        usuario? ObterPorId(int id);

        void Adicionar(usuario usu);

        void Atualizar(usuario usu);

        void Remover(int id);

    }
}
