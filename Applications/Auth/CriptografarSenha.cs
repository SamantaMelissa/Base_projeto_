using estrutura_prova2_saep.Exceptions;
using System.Security.Cryptography;
using System.Text;

namespace estrutura_prova2_saep.Applications.Auth
{
    public class CriptografarSenha
    {
        public static byte[] HashSenha(string senha)
        {
            if (string.IsNullOrWhiteSpace(senha))
            {
                throw new DomainException("Senha é obrigatoria");
            }

            using var sha256 = SHA256.Create();
            return sha256.ComputeHash(Encoding.UTF8.GetBytes(senha));
        }
    }
}
