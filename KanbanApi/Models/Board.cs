using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace KanbanApi.Models;

public class Board
{
    public int ID { get; set; }

    public string Name { get; set; } = string.Empty;

    public ICollection<Column> Columns {get; set;} = new List<Column>();

    public ICollection<BoardMember> BoardMembers {get; set; } = new List<BoardMember>();
    
}