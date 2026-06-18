using estrutura_prova2_saep.Context;
using estrutura_prova2_saep.Interfaces;
using estrutura_prova2_saep.Models;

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
            return _context.Usuario.ToList();
        }

        public void Adicionar(Usuario usuario)
        {
            _context.Usuario.Add(usuario);
            _context.SaveChanges();
        }
    }
}
