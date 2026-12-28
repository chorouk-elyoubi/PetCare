using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PetCare.Models;

namespace PetCare.ViewModels;

public partial class ProfileViewModel : ObservableObject
{
    private readonly MainViewModel _main;
    private readonly Owner? _owner;

    public string Email { get; }
    public bool IsOwner => _owner is not null;
    public string Name => _owner?.Name ?? "Personnel du centre";

    public string Phone => _owner?.Phone ?? "";
    public string Address => _owner?.Address ?? "";
    public string Subtitle => _owner is null ? "Personnel"
        : $"Propriétaire · {_main.Owners.CountAnimals(_owner.Id)} animaux";

    [ObservableProperty] private bool isEditing;
    [ObservableProperty] private string editName = "";
    [ObservableProperty] private string editPhone = "";
    [ObservableProperty] private string editAddress = "";
    [ObservableProperty] private string error = "";

    public ProfileViewModel(MainViewModel main, User user)
    {
        _main = main;
        Email = user.Email;
        // Un propriétaire ne charge que sa propre fiche
        if (user.Role == UserRole.Proprietaire) _owner = main.Owners.GetByEmail(user.Email);
    }

    [RelayCommand]
    private void Edit()
    {
        EditName = Name;
        EditPhone = Phone;
        EditAddress = Address;
        Error = "";
        IsEditing = true;
    }

    [RelayCommand]
    private void Save()
    {
        if (_owner is null) return;
        if (string.IsNullOrWhiteSpace(EditName) || EditPhone.Count(char.IsDigit) < 10)
        {
            Error = "Saisissez un nom et un téléphone complet.";
            return;
        }
        _owner.Name = EditName.Trim();
        _owner.Phone = EditPhone.Trim();
        _owner.Address = EditAddress.Trim();
        _main.Owners.Update(_owner);
        IsEditing = false;
        OnPropertyChanged(nameof(Name));
        OnPropertyChanged(nameof(Phone));
        OnPropertyChanged(nameof(Address));
    }

    [RelayCommand] private void Cancel() => IsEditing = false;
    [RelayCommand] private void Logout() => _main.ShowLogin();
}
