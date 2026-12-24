using SQLite;

namespace PetCare.Models;

[Table("treatments")]
public class Treatment
{
    [PrimaryKey, AutoIncrement, Column("id")]
    public int Id { get; set; }

    [Indexed, Column("animal_id")]
    public int AnimalId { get; set; }
    [Column("description")]
    public string Description { get; set; } = "";
    [Column("start_date")]
    public DateTime StartDate { get; set; }
    [Column("end_date")]
    public DateTime EndDate { get; set; }
    [Column("notes")]
    public string Notes { get; set; } = "";
}