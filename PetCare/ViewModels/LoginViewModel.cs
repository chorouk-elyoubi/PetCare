using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PetCare.Models;

namespace PetCare.ViewModels;

public partial class LoginViewModel(MainViewModel main) : ObservableObject
{
    [ObservableProperty] private string email = "";
    [ObservableProperty] private string password = "";
    [ObservableProperty] private string error = "";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Title), nameof(Subtitle), nameof(SwitchText), nameof(IsOwner))]
    private bool isStaff;

    public bool IsOwner => !IsStaff;
    public string Title => IsStaff ? "Accès personnel" : "Bienvenue !";
    public string Subtitle => IsStaff ? "Connectez-vous avec le compte du centre." : "Connectez-vous pour accéder à votre espace.";
    public string SwitchText => IsStaff ? "Accès propriétaire" : "Accès personnel";

    [RelayCommand]
    private void Login()
    {
        if (string.IsNullOrWhiteSpace(Email) || Password.Length == 0)
        {
            Error = "Saisissez votre e-mail et votre mot de passe.";
            return;
        }
        var user = main.Users.Login(Email, Password);
        var expected = IsStaff ? UserRole.Personnel : UserRole.Proprietaire;
        if (user is null || user.Role != expected)
            Error = "E-mail ou mot de passe incorrect pour cet accès.";
        else
            main.ShowHome(user);
    }

    [RelayCommand] private void Switch() { IsStaff = !IsStaff; Email = Password = Error = ""; }
    [RelayCommand] private void Register() => main.ShowRegister();
    [RelayCommand] private void Back() => main.ShowWelcome();
}
