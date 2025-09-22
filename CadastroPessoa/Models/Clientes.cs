namespace CadastroPessoa.Models
{
    public class Cliente
    {
        public int Id { get; set; } 
        public string? Nome { get; set; } = string.Empty;
        public string? CPF  { get; set;}=string.Empty;
        public DateTime? DataNascimento { get; set; } 
        public string Sexo { get; set; }= string.Empty;
        
    }
}
