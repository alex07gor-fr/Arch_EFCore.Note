namespace Arch.EFCore;

public class Note
{
    public int Id { get; set; }

    public required string Text { get; set; }

    public DateTimeOffset CreatedAt { get; set; }
}