namespace estrutura_prova2_saep.DTOs.usuarioDto
{
    public class LerUsuarioDto
    {
        public int usuarioID {  get; set; }

        public string Nome { get; set; } = string.Empty;

        public string cpf { get; set; } = string.Empty;

        public string email { get; set; } = string.Empty;

        public int tipoUsuarioID { get; set; }

        public string nomeTipo { get; set; } = string.Empty;
    }
}
