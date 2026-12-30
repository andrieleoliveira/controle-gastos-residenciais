namespace ControleGastos.Api.Entities
{
    public class Receita
    {
        public int Id { get; set; }
        public required string Descricao { get; set; }
        public decimal Valor { get; set; }
        public DateOnly DataRecebimento { get; set; }
        public int CategoriaId { get; set; }
        public Categoria? Categoria { get; set; }
        public int RecebidoPorId { get; set; }
        public Pessoa? RecebidoPor { get; set; }
    }
}
