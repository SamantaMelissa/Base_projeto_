namespace estrutura_prova2_saep.DTOs.UsuarioDto
{
    public class CriarUsuarioDto
    {
        public string Nome { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Senha { get; set; } = null!;
        public int IdTipoUsuario { get; set; }
    }
}
