using System.ComponentModel.DataAnnotations;

namespace CrazyMusicians.Api.DTOs;

public class CreateMusicianDto
{
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string Name { get; set; } = null!;

    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string Profession { get; set; } = null!;

    [Required]
    [StringLength(250, MinimumLength = 5)]
    public string FunFeature { get; set; } = null!;
}
