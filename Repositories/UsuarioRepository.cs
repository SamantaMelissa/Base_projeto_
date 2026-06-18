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

        public void AtualizarUsuario(usuario user)
        {
            usuario usuarioBanco = _context.usuario.Find(user.id_usuario);

            if (usuarioBanco == null)
            {
                return;
            }

            usuarioBanco.email = user.email;
            usuarioBanco.nome = user.nome;
            usuarioBanco.senha = user.senha;
            usuarioBanco.tipo_usuario = user.tipo_usuario;

            _context.SaveChanges();
        }

        public void AtualizarUsuario(int id)
        {
            throw new NotImplementedException();
        }

        public void CadastrarUsuario(usuario usuario)
        {
            _context.usuario.Add(usuario);
            _context.SaveChanges();
        }

        public void DeletarUsuario(int id)
        {
            usuario user = _context.usuario.FirstOrDefault(usuario => usuario.id_usuario == id);

            if (user == null) throw new Exception("Usuário não existe");

            _context.usuario.Remove(user);
            _context.SaveChanges();
        }

        public List<usuario> ListarUsuarios()
        {
            return _context.usuario.ToList();
        }
    }
}
