using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CrazyMusicians.Api.Models;

public class Musician
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = null!;

    [Required]
    [MaxLength(100)]
    public string Profession { get; set; } = null!;

    [Required]
    [MaxLength(250)]
    public string FunFeature { get; set; } = null!;
}
