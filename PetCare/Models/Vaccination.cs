using SQLite;

namespace PetCare.Models;

[Table("vaccinations")]
public class Vaccination
{
    [PrimaryKey, AutoIncrement, Column("id")]
    public int Id { get; set; }

    [Indexed, Column("animal_id")]
    public int AnimalId { get; set; }
    [Column("vaccine")]
    public string Vaccine { get; set; } = "";
    [Column("date")]
    public DateTime Date { get; set; }
    [Column("next_date")]
    public DateTime NextDate { get; set; }
    [Column("notes")]
    public string Notes { get; set; } = "";
}