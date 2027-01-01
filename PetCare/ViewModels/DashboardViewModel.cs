using PetCare.Models;

namespace PetCare.ViewModels;

public record DashboardAnimalItem(Animal Animal)
{
    public string Age
    {
        get
        {
            var today = DateTime.Today;
            int months = (today.Year - Animal.BirthDate.Year) * 12 + today.Month - Animal.BirthDate.Month;
            if (today.Day < Animal.BirthDate.Day) months--;

            if (months < 12) return $"{months} mois";
            return months < 24 ? "1 an" : $"{months / 12} ans";
        }
    }

    public bool HasPhoto => !string.IsNullOrWhiteSpace(Animal.PhotoPath);
}

// Accueils : personnel (RF-60) et propriétaire (RF-61)
public class DashboardViewModel
{
    public bool IsStaff { get; }
    public bool IsOwner => !IsStaff;
    public string Greeting { get; } = "Bonjour !";

    // Personnel
    public int ReminderCount { get; }
    public int AnimalCount { get; }
    public int TodayCount { get; }

    // Propriétaire
    public List<Animal> MyAnimals { get; } = [];
    public List<DashboardAnimalItem> AnimalCards { get; } = [];
    public bool HasAnimals => MyAnimals.Count > 0;
    public string NextAppointment { get; private set; } = "Aucun rendez-vous prévu pour le moment";
    public bool HasNextAppointment { get; private set; }
    public string NextReminder { get; } = "Aucun rappel prévu.";
    public string NextReminderAnimalName { get; private set; } = "";
    public string NextReminderVaccine { get; private set; } = "";
    public string NextReminderDate { get; private set; } = "";
    public bool HasNextReminder { get; private set; }

    public DashboardViewModel(MainViewModel main, User user)
    {
        IsStaff = user.Role == UserRole.Personnel;
        if (IsStaff)
        {
            ReminderCount = new RemindersViewModel(main).Items.Count;
            AnimalCount = main.Animals.GetAll().Count;
            TodayCount = main.Appointments.GetByDay(DateTime.Today)
                .Count(a => a.Status != AppointmentStatus.Annule);
            return;
        }

        var owner = main.Owners.GetByEmail(user.Email);
        if (owner is null) return;

        Greeting = $"Bonjour {owner.Name} !";
        MyAnimals = main.Animals.GetByOwner(owner.Id);
        AnimalCards.AddRange(MyAnimals.Select(animal => new DashboardAnimalItem(animal)));

        var rdv = main.Appointments.GetByOwner(owner.Id)
            .Where(a => a.DateTime > DateTime.Now && a.Status != AppointmentStatus.Annule)
            .OrderBy(a => a.DateTime).FirstOrDefault();
        if (rdv is not null)
        {
            NextAppointment = $"{MyAnimals.First(a => a.Id == rdv.AnimalId).Name}, le {rdv.DateTime:dd/MM/yyyy} à {rdv.DateTime:HH:mm}";
            HasNextAppointment = true;
        }

        // Le rappel le plus proche (ou en retard) parmi ses animaux
        var next = main.Vaccinations.GetReminders(36500)
            .FirstOrDefault(v => MyAnimals.Any(a => a.Id == v.AnimalId));
        if (next is not null)
        {
            string name = MyAnimals.First(a => a.Id == next.AnimalId).Name;
            NextReminder = $"{name} : {next.Vaccine}, le {next.NextDate:dd/MM/yyyy}";
            NextReminderAnimalName = name;
            NextReminderVaccine = next.Vaccine;
            NextReminderDate = next.NextDate.ToString("dd/MM/yyyy");
            HasNextReminder = true;
        }
    }
}