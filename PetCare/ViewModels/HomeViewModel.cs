using CommunityToolkit.Mvvm.ComponentModel;
using PetCare.Models;

namespace PetCare.ViewModels;

public record Tab(string Title, string Icon = "", bool IsPaw = false);
public record PlaceholderViewModel(string Message);

public partial class HomeViewModel : ObservableObject
{
    private readonly MainViewModel _main;
    private readonly User _user;

    public List<Tab> Tabs { get; }

    [ObservableProperty] private Tab selected;
    [ObservableProperty] private object? page;

    public HomeViewModel(MainViewModel main, User user)
    {
        _main = main;
        _user = user;

        // Chaque rôle voit seulement ses pages (RF-03, RNF-05)
        Tabs = user.Role == UserRole.Personnel
            ? [new("Accueil", "\uE80F"), new("Propriétaires", "\uE716"), new("Animaux", IsPaw: true),
               new("Rendez-vous", "\uE787"), new("Rappels", "\uEA8F"), new("Profil", "\uE77B")]
            : [new("Accueil", "\uE80F"), new("Mes animaux", IsPaw: true),
               new("Rendez-vous", "\uE787"), new("Profil", "\uE77B")];

        selected = Tabs[0];
        OnSelectedChanged(selected);
    }

        partial void OnSelectedChanged(Tab value) => Page = value.Title switch
    {
        "Profil" => new ProfileViewModel(_main, _user),
        "Rappels" => new RemindersViewModel(_main),
        "Animaux" => new AnimalsViewModel(_main, ShowAnimal),
        _ => new PlaceholderViewModel($"La page « {value.Title} » arrive bientôt.")
    };

    // Ouvre la fiche ; « Retour » recharge la page de l'onglet actif
    private void ShowAnimal(Animal animal) =>
        Page = new AnimalDetailViewModel(_main, animal, () => OnSelectedChanged(Selected));
}