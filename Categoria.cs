namespace MeuProjetoLocal;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;




public class Categoria
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("name")]
    public string Name { get; set; } = string.Empty;

    // Propriedade de navegação (Opcional: relacionamento 1 para N com Produto)
    public ICollection<Produto> Produtos { get; set; } = new List<Produto>();
}