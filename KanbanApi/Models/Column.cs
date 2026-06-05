using System.ComponentModel.DataAnnotations;

namespace KanbanApi.Models;

public class Column
{
    public int ID { get; set; }

    public string Name { get; set; } = string.Empty;

    public int BoardId { get; set; }

    public Board Board { get; set; } = null!;

    public ICollection<Card> Cards { get; set; } = new List<Card>();
    
}