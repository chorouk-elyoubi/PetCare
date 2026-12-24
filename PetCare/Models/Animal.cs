using SQLite;

namespace PetCare.Models;

[Table("animals")]
public class Animal
{
    [PrimaryKey, AutoIncrement, Column("id")]
    public int Id { get; set; }

    [Indexed, Column("owner_id")]
    public int OwnerId { get; set; }
    [Column("name")]
    public string Name { get; set; } = "";
    [Column("species")]
    public string Species { get; set; } = "";
    [Column("breed")]
    public string Breed { get; set; } = "";
    [Column("sex")]
    public string Sex { get; set; } = "";
    [Column("birth_date")]
    public DateTime BirthDate { get; set; }
    [Column("weight")]
    public double Weight { get; set; }
    [Column("photo_path")]
    public string? PhotoPath { get; set; }
}