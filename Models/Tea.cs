using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TeaWebApi.Models;

public class Tea
{
    [Key]
    public int Id { get; set; }

    [Required]
    [Column("Название")]
    public string Name { get; set; } = string.Empty;

    [Required]
    [Column("Вес (гр)")]
    public int Weight { get; set; }

    [Required]
    [Column("Цена")]
    public int Price { get; set; }
}