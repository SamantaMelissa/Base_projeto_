namespace estrutura_prova2_saep.DTOs.UsuarioDto
{
    public class LerUsuarioDto
    {
        public int IdUsuario { get; set; }
        public string Nome { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Senha { get; set; } = null!;
        public int IdTipoUsuario { get; set; }
    }
}
