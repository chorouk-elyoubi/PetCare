using System.Net.Mail;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PetCare.Models;

namespace PetCare.ViewModels;

// Ajout et modification (RF-12)
public partial class OwnerFormViewModel : ObservableObject
{
    private readonly MainViewModel _main;
    private readonly Action<object> _show;
    private readonly Owner _owner;

    public string Title => _owner.Id == 0 ? "Nouveau propriétaire" : "Modifier le dossier";
    public string ButtonText => _owner.Id == 0 ? "Ajouter le propriétaire" : "Enregistrer les modifications";

    [ObservableProperty] private string name;
    [ObservableProperty] private string phone;
    [ObservableProperty] private string email;
    [ObservableProperty] private string address;
    [ObservableProperty] private string error = "";

    public OwnerFormViewModel(MainViewModel main, Owner? owner, Action<object> show)
    {
        _main = main;
        _show = show;
        _owner = owner ?? new Owner();
        name = _owner.Name;
        phone = _owner.Phone;
        email = _owner.Email ?? "";
        address = _owner.Address;
    }

    [RelayCommand]
    private void Save()
    {
        string mail = Email.Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(Name) || Phone.Count(char.IsDigit) < 10)
            Error = "Saisissez un nom et un téléphone complet.";
        else if (!MailAddress.TryCreate(mail, out _))
            Error = "L’adresse e-mail n’est pas valide.";
        else if (_main.Owners.GetByEmail(mail) is { } other && other.Id != _owner.Id
                 || mail != _owner.Email && _main.Users.GetByEmail(mail) is not null)
            Error = "Cet e-mail est déjà utilisé.";
        else
        {
            _owner.Name = Name.Trim();
            _owner.Phone = Phone.Trim();
            _owner.Email = mail;
            _owner.Address = Address.Trim();
            if (_owner.Id == 0) _main.Owners.Add(_owner);
            else _main.Owners.Update(_owner);
            _show(new OwnerDetailViewModel(_main, _owner.Id, _show));
        }
    }

    [RelayCommand]
    private void Back() => _show(_owner.Id == 0
        ? new OwnersViewModel(_main, _show)
        : new OwnerDetailViewModel(_main, _owner.Id, _show));
}
