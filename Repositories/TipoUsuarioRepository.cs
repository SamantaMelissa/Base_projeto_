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

        public void Adicionar(tipoUsuario tipo)
        {
            _context.tipoUsuario.Add(tipo);
            _context.SaveChanges();
        }

        public List<tipoUsuario> Listar()
        {
            return _context.tipoUsuario.ToList();
        }

        public void Remover(int id)
        {
            tipoUsuario? tipoUsuairoBanco =
                _context.tipoUsuario.FirstOrDefault(tipoUsuario => tipoUsuario.id_tipoUsuario == id);

            if (tipoUsuairoBanco == null)
            {
                return;
            }

            _context.tipoUsuario.Remove(tipoUsuairoBanco);
            _context.SaveChanges();
        }
    }
}
