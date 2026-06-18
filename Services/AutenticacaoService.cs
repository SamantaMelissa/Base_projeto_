using estrutura_prova2_saep.Applications.Autenticacao;
using estrutura_prova2_saep.Context;
using estrutura_prova2_saep.Exceptions;
using estrutura_prova2_saep.Interfaces;
using estrutura_prova2_saep.DTOs.AutenticacaoDto;

namespace estrutura_prova2_saep.Services
{
    public class AutenticacaoService
    {
        private readonly IUsuarioRepository _repository;

        private readonly GeradorTokenJwt _tokenJwt;

        public AutenticacaoService(IUsuarioRepository repository, GeradorTokenJwt tokenJwt)
        {
            _repository = repository;
            _tokenJwt = tokenJwt;
        }

        // Compara a hash SHA256
        private static bool VerificarSenha(string senhaDigitada, byte[] senhaHashBanco)
        {
            using var sha = System.Security.Cryptography.SHA256.Create();
            var hashDigitado = sha.ComputeHash(System.Text.Encoding.UTF8.GetBytes(senhaDigitada));

            return hashDigitado.SequenceEqual(senhaHashBanco);
        }

        public TokenDto Login(LoginDto loginDto)
        {
            usuario usuarioDto = _repository.ObterPorNome(loginDto.Nome);

            if (usuarioDto == null)
            {
                throw new DomainException("Nome inválido.");
            }

            // Gerando o token
            var token = _tokenJwt.GerarToken(usuarioDto);

            TokenDto novoToken = new TokenDto { Token = token };

            return novoToken;
        }
    }
}
