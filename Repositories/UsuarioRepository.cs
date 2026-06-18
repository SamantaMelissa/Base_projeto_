using Context;
using estrutura_prova2_saep.Interfaces;
using estrutura_prova2_saep.Models;

namespace estrutura_prova2_saep.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly AppDbContext _context;

        public UsuarioRepository(AppDbContext context) => _context = context;


        public List<Usuario> Listar()
        {
            return _context.Usuario.ToList();
        }

        public Usuario BuscarPorId(int id)
        {
            return _context.Usuario.Find(id);
        }

        public Usuario BuscarPorNome(string nome)
        {
            return _context.Usuario.FirstOrDefault(usuario => usuario.Nome == nome);
        }

        public Usuario BuscarPorCargo(string cargo)
        {
            return _context.Usuario.Find(cargo);
        }

        public void Adicionar(Usuario usuario)
        {
            _context.Usuario.Add(usuario);
            _context.SaveChanges();
        }


        public void Atualizar(int usuarioId, Usuario usuario)
        {
            var usuarioBanco = _context.Usuario.FirstOrDefault(usuarioVar => usuarioVar.IdUsuario == usuarioId);

            if (usuarioBanco == null) return;

            usuarioBanco.Nome = usuario.Nome;
            //usuarioBanco.Email
            usuarioBanco.Nif = usuario.Nif;
            usuarioBanco.Cargo = usuario.Cargo;
            usuarioBanco.TipoUsuario = usuario.TipoUsuario;

        }


        public void Remover(int id)
        {
            _context.Remove(id);
            _context.SaveChanges();
        }

    }
}
