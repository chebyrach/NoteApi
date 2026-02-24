namespace Models;

public class User
{
    public int Id { get; set; }
    public string Nickname { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;

    public List<Note> Notes { get; set; } = new();
}