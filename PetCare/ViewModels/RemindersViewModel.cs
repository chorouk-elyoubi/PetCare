namespace PetCare.ViewModels;

public record ReminderItem(string AnimalName, string Vaccine, DateTime DueDate,
                           string OwnerName, string Phone)
{
    public bool IsLate => DueDate.Date < DateTime.Today;

    public string Status
    {
        get
        {
            int days = (DueDate.Date - DateTime.Today).Days;
            if (days < 0) return $"En retard de {-days} j";
            return days == 0 ? "À faire aujourd’hui" : $"Dans {days} j";
        }
    }
}

// Vaccins à refaire dans les 30 jours ou en retard (RF-51)
public class RemindersViewModel
{
    public List<ReminderItem> Items { get; } = [];
    public bool IsEmpty => Items.Count == 0;

    // ownerId = null : tous les rappels (personnel)
    public RemindersViewModel(MainViewModel main, int? ownerId = null)
    {
        foreach (var vaccination in main.Vaccinations.GetReminders())
        {
            var animal = main.Animals.GetById(vaccination.AnimalId);
            if (animal is null || (ownerId is not null && animal.OwnerId != ownerId)) continue;

            var owner = main.Owners.GetById(animal.OwnerId);
            Items.Add(new ReminderItem(animal.Name, vaccination.Vaccine, vaccination.NextDate,
                                       owner?.Name ?? "Inconnu", owner?.Phone ?? ""));
        }
    }
}