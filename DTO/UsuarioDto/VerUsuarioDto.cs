namespace estrutura_prova2_saep.DTO.UsuarioDto
{
    public class VerUsuarioDto
    {
        public int id_usuario { get; set; }
        public string nome { get; set; } = null!;
        public string email { get; set; } = null!;
        public string? tipo_usuario { get; set; }

    }
}
