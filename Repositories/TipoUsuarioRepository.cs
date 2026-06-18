using estrutura_prova2_saep.Contexts;
using estrutura_prova2_saep.Domains;
using estrutura_prova2_saep.Interfaces;

namespace estrutura_prova2_saep.Repositories
{
    public class TipoUsuarioRepository : ITipoUsuarioRepository
    {
        private readonly empresaContext _context;

        public TipoUsuarioRepository(empresaContext context)
        {
            _context = context;
        }

        public List<tipo_usuario> Listar()
        {
            return _context.tipo_usuario.ToList();
        }

      
        public void Adicionar(tipo_usuario tipoUsuario)
        {
            _context.tipo_usuario.Add(tipoUsuario);
            _context.SaveChanges();
        }

      
    }
}
