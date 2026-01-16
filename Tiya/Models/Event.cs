using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Tiya.Models;

public class Event
{
    [Key] 
    public int Id { get; set; }

    [Required(ErrorMessage = "Введите название события")]
    [StringLength(100, MinimumLength = 3)]
    public string Title { get; set; }

    [MaxLength(2000)]
    public string Description { get; set; }

    [DataType(DataType.Date)]
    public DateTime EventDate { get; set; }

    [Column(TypeName = "decimal(18,2)")] 
    public decimal TicketPrice { get; set; }

    public string? ImagePath { get; set; }

    public int CategoryId { get; set; }

    [ForeignKey("CategoryId")] 
    public Category Category { get; set; }
}