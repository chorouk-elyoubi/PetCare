using SQLite;

namespace PetCare.Models;

public enum AppointmentStatus { EnAttente, Confirme, Annule, Refuse }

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
    [Column("description")]
    public string Description { get; set; } = "";
    [Column("refusal_reason")]
    public string RefusalReason { get; set; } = "";
    [Column("status")]
    public AppointmentStatus Status { get; set; }
}