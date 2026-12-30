namespace ControleGastos.Api.Entities
{
    public class Categoria
    {
        public int Id { get; set; }
        public required string Nome { get; set; }
        public TipoCategoria Tipo { get; set; }
    }
}