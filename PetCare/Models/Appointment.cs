using SQLite;

namespace PetCare.Models;

public enum AppointmentStatus { EnAttente, Confirme, Annule }

[Table("appointments")]
public class Appointment
{
    [PrimaryKey, AutoIncrement, Column("id")]
    public int Id { get; set; }

    [Indexed, Column("animal_id")]
    public int AnimalId { get; set; }
    [Column("date_time")]
    public DateTime DateTime { get; set; }
    [Column("reason")]
    public string Reason { get; set; } = "";
    [Column("status")]
    public AppointmentStatus Status { get; set; }
}