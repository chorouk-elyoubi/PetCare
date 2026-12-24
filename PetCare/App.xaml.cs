using System.Windows;
using PetCare.Data;
using PetCare.Models;
using PetCare.Repositories;
using PetCare.ViewModels;

namespace PetCare;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        var database = new DatabaseService();
        var users = new UserRepository(database);
        var owners = new OwnerRepository(database);

        // Données de test
        users.EnsureStaffAccount();
        if (owners.GetByEmail("amal.bennani@example.com") is null)
            owners.Add(new Owner { Name = "Amal Bennani", Phone = "06 61 24 38 52", Email = "amal.bennani@example.com" });
        if (owners.GetByEmail("chorouk2008@gmail.com") is null)
            owners.Add(new Owner { Name = "Chorouk", Phone = "0666566287", Email = "chorouk2008@gmail.com" });
        new MainWindow { DataContext = new MainViewModel(users, owners) }.Show();
    }
}
