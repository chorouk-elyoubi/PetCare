using System.Net.Mail;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PetCare.Models;

namespace PetCare.ViewModels;

public partial class RegisterViewModel(MainViewModel main) : ObservableObject
{
    [ObservableProperty] private string name = "";
    [ObservableProperty] private string phone = "";
    [ObservableProperty] private string email = "";
    [ObservableProperty] private string password = "";
    [ObservableProperty] private string confirm = "";
    [ObservableProperty] private string error = "";

    [RelayCommand]
    private void SignUp()
    {
        Error = Validate();
        if (Error.Length > 0) return;

        var owner = main.Owners.GetByEmail(Email)!;
        owner.Name = Name.Trim();
        owner.Phone = Phone.Trim();
        main.Owners.Update(owner);
        main.ShowHome(main.Users.Create(Email, Password, UserRole.Proprietaire));
    }

    private string Validate()
    {
        if (string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(Phone) || string.IsNullOrWhiteSpace(Email))
            return "Remplissez tous les champs.";
        if (Phone.Count(char.IsDigit) < 10) return "Le numéro de téléphone est incomplet.";
        if (!MailAddress.TryCreate(Email.Trim(), out _)) return "L’adresse e-mail n’est pas valide.";
        if (Password.Length < 8) return "Le mot de passe doit avoir au moins 8 caractères.";
        if (Password != Confirm) return "Les deux mots de passe sont différents.";
        if (main.Users.GetByEmail(Email) is not null) return "Un compte existe déjà avec cet e-mail.";
        if (main.Owners.GetByEmail(Email) is null) return "E-mail inconnu : contactez le centre pour l’enregistrer.";
        return "";
    }

    [RelayCommand] private void Back() => main.ShowLogin();
}
