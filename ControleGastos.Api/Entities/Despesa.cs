namespace ControleGastos.Api.Entities
{
    public class Despesa
    {
        public int Id { get; set; }
        public required string Descricao { get; set; }
        public decimal Valor { get; set; }
        public DateOnly DataVencimento { get; set; }

        public int CategoriaId { get; set; }
        public Categoria? Categoria { get; set; }
           
        public DateOnly? DataPagamento { get; set; }
        public int? PagoPorId { get; set; }
        public Pessoa? PagoPor { get; set; }
    }
}
