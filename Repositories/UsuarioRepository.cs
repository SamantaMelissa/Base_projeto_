using estrutura_prova2_saep.Contexts;
using estrutura_prova2_saep.Domains;
using estrutura_prova2_saep.Interfaces;

namespace estrutura_prova2_saep.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {

        private readonly empresaContext _context;
        public UsuarioRepository(empresaContext context)
        {
            _context = context;
        }
        public void Adicionar(usuario usuario)
        {
            _context.Add(usuario);
            _context.SaveChanges(); 
        }

        public bool TipoUsuarioExiste(int id)
        {
            return _context.tipoUsuario.Any(t => t.id_tipoUsuario == id);
        }
    }
}
