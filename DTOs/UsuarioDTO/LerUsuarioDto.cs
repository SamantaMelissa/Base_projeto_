namespace estrutura_prova2_saep.DTOs.UsuarioDTO
{
    public class LerUsuarioDto
    {
        public int id_usuario { get; set; }

        public string nome { get; set; } = null!;

        public string email { get; set; } = null!;

        public string senha { get; set; } = null!;
    }
}
