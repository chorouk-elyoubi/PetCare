using PetCare.Models;

namespace PetCare.ViewModels;

// Accueils : personnel (RF-60) et propriétaire (RF-61)
public class DashboardViewModel
{
    public bool IsStaff { get; }
    public bool IsOwner => !IsStaff;
    public string Greeting { get; } = "Bonjour !";

    // Personnel
    public int ReminderCount { get; }
    public int AnimalCount { get; }

    // Propriétaire
    public List<Animal> MyAnimals { get; } = [];
    public string NextReminder { get; } = "Aucun rappel prévu.";

    public DashboardViewModel(MainViewModel main, User user)
    {
        IsStaff = user.Role == UserRole.Personnel;
        if (IsStaff)
        {
            ReminderCount = new RemindersViewModel(main).Items.Count;
            AnimalCount = main.Animals.GetAll().Count;
            return;
        }

        var owner = main.Owners.GetByEmail(user.Email);
        if (owner is null) return;

        Greeting = $"Bonjour {owner.Name} !";
        MyAnimals = main.Animals.GetByOwner(owner.Id);

        // Le rappel le plus proche (ou en retard) parmi ses animaux
        var next = main.Vaccinations.GetReminders(36500)
            .FirstOrDefault(v => MyAnimals.Any(a => a.Id == v.AnimalId));
        if (next is not null)
        {
            string name = MyAnimals.First(a => a.Id == next.AnimalId).Name;
            NextReminder = $"{name} : {next.Vaccine}, le {next.NextDate:dd/MM/yyyy}";
        }
    }
}