using estrutura_prova2_saep.Contexts;
using estrutura_prova2_saep.Domains;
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

        public List<Usuario> Listar()
        {
            return _context.Usuario
                .Include(i => i.TipoUsuarioID)
                .AsNoTracking()
                .ToList();
        }

        public Usuario ObterPorId(Guid id)
        {
            return _context.Usuario
                .Include(i => i.TipoUsuarioID)
                .FirstOrDefault(i => i.UsuarioID == id);
        }
        public void Cadastrar(Usuario usuario)
        {
            _context.Usuario.Add(usuario);
            _context.SaveChanges();
        }

        public void Atualizar(Guid id, Usuario usuario)
        {
            Usuario usuarioBanco = _context.Usuario.Find(id);
            usuarioBanco.Nome = usuario.Nome;
            usuarioBanco.Email = usuario.Email;
            usuarioBanco.Senha = usuario.Senha;
            usuarioBanco.TipoUsuarioID = usuario.TipoUsuarioID;

            _context.SaveChanges();
        }

        public void Deletar(Guid id)
        {
            Usuario usuario = _context.Usuario.Find(id);
            if (usuario == null)
            {
                return;
            }
            _context.Usuario.Remove(usuario);
            _context.SaveChanges();
        }
    }
}