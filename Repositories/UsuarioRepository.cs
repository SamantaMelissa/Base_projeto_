using estrutura_prova2_saep.Context;
using estrutura_prova2_saep.Interfaces;
using estrutura_prova2_saep.Models;
using Microsoft.EntityFrameworkCore;

namespace estrutura_prova2_saep.Repositories
{
    public class UsuarioRepository:IUsuarioRepository
    {
        private readonly empresaContext _context;

        public UsuarioRepository(empresaContext context)
        {
            _context = context;
        }

        public List<Usuario> Listar()
        {
            return _context.usuarios.ToList();
        }
        public Usuario? ObterPorId(int id)
        {
            return _context.usuarios.Find(id);
        }
        public List<Usuario> ListarPorTipo(string nomeTipo)
        {
            return _context.usuarios.Include(tipo => tipo.tipo_usuario == nomeTipo).ToList();
        }
        public void Adicionar(Usuario usuario)
        {
            _context.usuarios.Add(usuario);
            _context.SaveChanges();
        }
        public void Atualizar(Usuario usuario)
        {
            Usuario usuarioBanco = _context.usuarios.FirstOrDefault(u => u.id_usuario == usuario.id_usuario);

            if (usuarioBanco == null)
            {
                return;
            }

            usuarioBanco.nome_usuario = usuario.nome_usuario;
            usuarioBanco.tipo_usuario = usuario.tipo_usuario;
        }
        public void Remover(int id)
        {
            Usuario usuarioBanco = _context.usuarios.FirstOrDefault(u => u.id_usuario == id);

            if(usuarioBanco == null)
            {
                return;
            }

            _context.usuarios.Remove(usuarioBanco);
            _context.SaveChanges();
        }
    }
}
