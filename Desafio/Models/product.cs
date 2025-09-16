namespace Desafio.Models;

public class Produto
{
    public int Id { get; set; }
    public string Nome { get; set; }
    public decimal Preco { get; set; }
    public bool Ativo { get; set; } = true;
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;

  
    public int CategoriaId { get; set; }

    public Categoria Categoria { get; set; }
}