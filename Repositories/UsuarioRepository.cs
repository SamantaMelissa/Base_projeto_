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

        public void Adicionar(usuario usu)
        {
            _context.usuario.Add(usu);
            _context.SaveChanges();
        }

        public void Atualizar(usuario usu)
        {
            usuario? usuarioBanco = _context.usuario.FirstOrDefault(usuarioAux => usuarioAux.id_usuario == usu.id_usuario); 

            if (usuarioBanco == null)
            {
                return;
            }

            usuarioBanco.nome = usu.nome;
            usuarioBanco.senha = usu.senha;
            usuarioBanco.id_tipoUsuario = usu.id_tipoUsuario;

            _context.SaveChanges();
        }

        public List<usuario> Listar()
        {
            return _context.usuario.ToList();
        }

        public usuario? ObterPorId(int id)
        {
            return _context.usuario.Find(id);
        }

        public void Remover(int id)
        {
            usuario? usuarioBanco = _context.usuario.FirstOrDefault(usuarioAux => usuarioAux.id_usuario == id);

            if (usuarioBanco == null)
            {
                return;
            }

                
            _context.usuario.Remove(usuarioBanco);
            _context.SaveChanges();
        }
    }
}
