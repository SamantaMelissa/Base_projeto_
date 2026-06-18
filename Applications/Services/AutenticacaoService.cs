using estrutura_prova2_saep.Applications.Autentificacao;
using estrutura_prova2_saep.Interfaces;
using estrutura_prova2_saep.Models;
using estrutura_prova2_saep.Exceptions;
using estrutura_prova2_saep.DTO.JWT;

namespace estrutura_prova2_saep.Applications.Services
{
    public class AutenticacaoService
    {
        private readonly GeradorTokenJwt _token;
        private readonly IUsuarioRepository _repository;

        public AutenticacaoService(GeradorTokenJwt token, IUsuarioRepository repository)     
        
        { _token = token; _repository = repository; }


        public void GerarTOKEN(Usuario usuario)
        {
            Usuario usuarioBanco = _repository.BuscarPorId(usuario.IdUsuario);

            if (usuarioBanco.Cargo != "Admin")
                throw new DomainException("Usuário não encontrado");

            

        }
    }
}

