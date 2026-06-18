namespace estrutura_prova2_saep.DTO.Usuario
{
    public class LerUsuarioDTO
    {

        public string Nome { get; set; } = string.Empty;
        public string NIF { get; set; } = string.Empty;

        public bool? StatusUsuario { get; set; }
        public string TipoUsuario { get; set; } = string.Empty;
        public string Cargo { get; set; } = string.Empty;

    }
}
