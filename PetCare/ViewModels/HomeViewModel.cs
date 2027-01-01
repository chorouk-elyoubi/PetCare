using System.ComponentModel;
using System.Windows;
using System.Windows.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PetCare.Models;
using PetCare.Views;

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
    private ProfileViewModel? _activeProfile;

    public string ProfileInitials => _activeProfile?.Initials ?? "";
    public bool IsProfileSelected => Selected.Title == "Profil";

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

        // Alerte affichée après l'ouverture de l'accueil (RF-52)
        Application.Current.Dispatcher.InvokeAsync(ShowAlert, DispatcherPriority.ApplicationIdle);
    }

    partial void OnSelectedChanged(Tab value)
    {
        Page = value.Title switch
        {
            "Accueil" => new DashboardViewModel(_main, _user),
            "Profil" => new ProfileViewModel(_main, _user),
            "Rappels" => new RemindersViewModel(_main),
            "Rendez-vous" => new AppointmentsViewModel(_main, _user),
            "Propriétaires" when _user.Role == UserRole.Personnel => new OwnersViewModel(_main, p => Page = p),
            "Mes animaux" => new MyAnimalsViewModel(_main, _user, p => Page = p),
            "Animaux" => new AnimalsViewModel(_main, ShowAnimal),
            _ => new PlaceholderViewModel($"La page « {value.Title} » arrive bientôt.")
        };
        if (_activeProfile is not null)
            _activeProfile.PropertyChanged -= OnActiveProfilePropertyChanged;
        _activeProfile = Page as ProfileViewModel;
        if (_activeProfile is not null)
            _activeProfile.PropertyChanged += OnActiveProfilePropertyChanged;
        OnPropertyChanged(nameof(ProfileInitials));
        OnPropertyChanged(nameof(IsProfileSelected));
    }

    private void OnActiveProfilePropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(ProfileViewModel.Initials))
            OnPropertyChanged(nameof(ProfileInitials));
    }

    // Ouvre la fiche ; « Retour » recharge la page de l'onglet actif
    private void ShowAnimal(Animal animal) =>
        Page = new AnimalDetailViewModel(_main, animal, () => OnSelectedChanged(Selected));

    [RelayCommand]
    private void NavigateTo(string title)
    {
        var destination = Tabs.FirstOrDefault(tab => tab.Title == title);
        if (destination is not null)
            Selected = destination;
    }

    private void ShowAlert()
    {
        int? ownerId = null; // null : tous les rappels (personnel)
        if (_user.Role == UserRole.Proprietaire)
        {
            var owner = _main.Owners.GetByEmail(_user.Email);
            if (owner is null) return;
            ownerId = owner.Id; // seulement ses animaux
        }

        var reminders = new RemindersViewModel(_main, ownerId).Items;
        if (reminders.Count == 0) return;

        new ReminderAlertWindow(reminders).ShowDialog();
    }
}