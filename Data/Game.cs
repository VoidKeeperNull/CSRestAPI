namespace CSRestAPI.Models;
public class Game
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public string? Platform { get; set; }
    public string? Genre { get; set; }
    public DateTime? ReleaseDate { get; set; }
    public string? Status { get; set; }
    public int? Rating { get; set; }
}