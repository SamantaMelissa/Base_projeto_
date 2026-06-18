using estrutura_prova2_saep.Contexts;
using estrutura_prova2_saep.Domains;
using estrutura_prova2_saep.Interfaces;
using Microsoft.EntityFrameworkCore.Query.Internal;
using System.Linq;

namespace estrutura_prova2_saep.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly empresaContext _context;

        public UsuarioRepository (empresaContext context)
        {
            _context = context;
        }   

        public List<usuario> listar()
        {
            return _context.usuario.ToList();
        }

        public usuario listarPorID(int id) {
            return _context.usuario.Find(id);
        }

        public void atualizar(usuario usuario) {

            usuario? usuarioBanco = _context.usuario.FirstOrDefault(usuarioAux => usuarioAux.id_usuario == usuario.id_usuario);

            if (usuarioBanco == null)
            {
                return;
            }

            usuarioBanco.nome = usuario.nome;
            usuarioBanco.email = usuario.email;
            usuarioBanco.senha = usuario.senha;

            _context.SaveChanges();
        }


        public void adicionar(usuario usuario) {
            _context.usuario.Add(usuario);
            _context.SaveChanges();
        }

        public void deletar(int id)
        {
            _context.Remove(id);
            _context.SaveChanges();
        }
    }
}
