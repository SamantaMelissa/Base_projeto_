using estrutura_prova2_saep.Aplications.Autenticacao;
using estrutura_prova2_saep.Domains;
using estrutura_prova2_saep.Dto.AutenticacaoDto;
using estrutura_prova2_saep.Interfaces;

namespace estrutura_prova2_saep.Applications.Services
{
    public class AutenticacaoService
    {
        private readonly IUsuarioRepository _repository;
        private readonly GeradorTokenJwt _TokenJwt;

        public AutenticacaoService(IUsuarioRepository repository, GeradorTokenJwt tokenJwt)
        {
            _repository = repository;
            _TokenJwt = tokenJwt;
        }

     

        public TokenDto Login(LoginDto loginDto)
        {
            usuario usuario = _repository.ObterPorNome(loginDto.nome);

            if (usuario == null)
            {
                throw new Exception("Email ou senha inválidos.");
            }


            //gerando o token 
            var token = _TokenJwt.GerarToken(usuario);

            TokenDto novoToken = new TokenDto { Token = token };
            return novoToken;
        }
    }
}
