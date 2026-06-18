namespace estrutura_prova2_saep.DTOs.usuarioDto
{
    public class CriarUsuarioDto
    {
        public string Nome { get; set; } = string.Empty;

        public string cpf {  get; set; } = string.Empty;

        public string email {  get; set; } = string.Empty;

        public string senha {  get; set; } = string.Empty;

        public int tipoUsuarioID { get; set; }
    }
}
