using estrutura_prova2_saep.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace estrutura_prova2_saep.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly EmpresaContext _context;

        public UsuarioRepository(EmpresaContext context)
        {
            _context = context;
        }

        public List<Usuario> Listar()
        {
            return _context.Usuarios
                .Include(tipo => tipo.TipoUsuario)
                .ToList();
        }

        public bool TipoUsuarioExiste(int tipoUsuarioId)
        {
            return _context.Usuarios.Any(u => u.TipoUsuarioId == tipoUsuarioId);
        }

        public void Adicionar(Usuario usuario)
        {
            _context.Usuarios.Add(usuario);
            _context.SaveChanges();
        }
    }
}
