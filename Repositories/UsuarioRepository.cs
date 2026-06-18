using estrutura_prova2_saep.Context;
using estrutura_prova2_saep.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace estrutura_prova2_saep.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly empresaContext _context;

        public UsuarioRepository(empresaContext context)
        {
            _context = context;
        }

        public List<usuario> Listar()
        {
            return _context.usuario.ToList();
        }

        public usuario BuscarPorId(int id)
        {
            return _context.usuario.FirstOrDefault(usuario => usuario.id_usuario == id);
        }

        public usuario? ObterPorNome(string nome)
        {
            return _context.usuario.First(usuario => usuario.nome == nome);
        }

        public void Adicionar(usuario usuario)
        {
            _context.usuario.Add(usuario);
            _context.SaveChanges();
        }

        public void Atualizar(usuario usuario)
        {
            usuario usuarioBanco = _context.usuario.Find(usuario.id_usuario);

            if (usuarioBanco == null)
            {
                return;
            }

            usuarioBanco.nome = usuario.nome;
            usuarioBanco.tipo = usuario.tipo;

            _context.SaveChanges();
        }
    }
}
