namespace ControleGastos.Api.Entities
{
    public class Pessoa
    {
        public int Id { get; set; }
        public required string Nome { get; set; }
        public DateOnly DataNascimento { get; set; }
    }
}
