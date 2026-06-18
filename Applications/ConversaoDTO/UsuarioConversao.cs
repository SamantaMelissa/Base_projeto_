using estrutura_prova2_saep.DTOs.UsuarioDto;
using estrutura_prova2_saep.Applications.Auth;
using estrutura_prova2_saep.Domains;

namespace estrutura_prova2_saep.Applications.Conversoes
{
    public class UsuarioConversao
    {
        public static LerUsuarioDto ConverterParaDto(Usuario usuario)
        {
            return new LerUsuarioDto
            {
                UsuarioID = usuario.UsuarioID,
                Nome = usuario.Nome,
                Email = usuario.Email,
                TipoUsuarioID = usuario.TipoUsuarioID,
            };
        }

        public static Usuario DtoParaDomains(CriarUsuarioDto usuario)
        {
            return new Usuario
            {
                Nome = usuario.Nome,
                Email = usuario.Email,
                TipoUsuarioID = usuario.TipoUsuarioID,
                Senha = CriptografarSenha.HashSenha(usuario.Senha),
            };
        }
    }
}
