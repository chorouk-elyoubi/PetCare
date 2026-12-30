using System.Windows;
using PetCare.Data;
using PetCare.Models;
using PetCare.Repositories;
using PetCare.Services;
using PetCare.ViewModels;

namespace PetCare;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        var database = new DatabaseService();
        var users = new UserRepository(database);
        var notificationPreferences = new UserNotificationPreferencesRepository(database);
        var centerContactInformation = new CenterContactInformationRepository(database);
        var owners = new OwnerRepository(database);

        // Données de test
        users.EnsureStaffAccount();
        if (owners.GetByEmail("amal.bennani@example.com") is null)
            owners.Add(new Owner { Name = "Amal Bennani", Phone = "06 61 24 38 52", Email = "amal.bennani@example.com" });
        if (owners.GetByEmail("chorouk2008@gmail.com") is null)
            owners.Add(new Owner { Name = "Chorouk", Phone = "0666566287", Email = "chorouk2008@gmail.com" });
        var animals = new AnimalRepository(database);
        var vaccinations = new VaccinationRepository(database);
        var treatments = new TreatmentRepository(database);
        var appointments = new AppointmentRepository(database);

        // Animaux de test (ajoutés une seule fois)
        var amal = owners.GetByEmail("amal.bennani@example.com");
        if (amal is not null && animals.GetAll().Count == 0)
        {
            var rex = new Animal
            {
                OwnerId = amal.Id,
                Name = "Rex",
                Species = "Chien",
                Breed = "Berger allemand",
                Sex = "Mâle",
                BirthDate = new DateTime(2022, 3, 10),
                Weight = 32
            };
            animals.Add(rex);
            animals.Add(new Animal
            {
                OwnerId = amal.Id,
                Name = "Mimi",
                Species = "Chat",
                Breed = "Siamois",
                Sex = "Femelle",
                BirthDate = new DateTime(2023, 6, 5),
                Weight = 4
            });
            vaccinations.Add(new Vaccination
            {
                AnimalId = rex.Id,
                Vaccine = "Rage",
                Date = DateTime.Today.AddYears(-1),
                NextDate = DateTime.Today.AddDays(10)
            });
        }
        new MainWindow
        {
            DataContext = new MainViewModel(
                users, notificationPreferences, centerContactInformation,
                owners, animals, vaccinations,
                new EmailService(), treatments, appointments)
        }.Show();
    }
}
