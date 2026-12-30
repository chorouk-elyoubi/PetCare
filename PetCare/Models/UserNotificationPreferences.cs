using SQLite;

namespace PetCare.Models;

[Table("user_notification_preferences")]
public class UserNotificationPreferences
{
    [PrimaryKey, Column("user_id")]
    public int UserId { get; set; }

    [Column("email_health_reminders")]
    public bool EmailHealthReminders { get; set; } = true;

    [Column("email_appointment_updates")]
    public bool EmailAppointmentUpdates { get; set; } = true;
}
