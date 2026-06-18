namespace estrutura_prova2_saep.Dto.AutenticacaoDto
{
    public class TokenDto
    {
        public string Token { get; set; } = null!;
        public DateTime Expiracao { get; set; }
    }
}
