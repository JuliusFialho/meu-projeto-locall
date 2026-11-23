namespace MeuProjetoLocal;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;




public class Produto
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("name")]
    public string Name { get; set; } = string.Empty;

    [Column("preco", TypeName = "decimal(10,2)")]
    public decimal Preco { get; set; }

    [Column("venda", TypeName = "decimal(10,2)")]
    public decimal Venda { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}