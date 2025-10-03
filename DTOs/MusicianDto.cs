namespace CrazyMusicians.Api.DTOs;

public class MusicianDto
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Profession { get; set; } = null!;
    public string FunFeature { get; set; } = null!;
}
