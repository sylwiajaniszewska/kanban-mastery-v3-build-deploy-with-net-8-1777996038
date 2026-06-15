namespace KanbanApi.Models;

public class Board
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public ICollection<Column> Columns { get; set; }
        = new List<Column>();

    public ICollection<BoardMember> Members { get; set; }
        = new List<BoardMember>();
}