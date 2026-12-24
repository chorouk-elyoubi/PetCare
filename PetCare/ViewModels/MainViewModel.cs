using CommunityToolkit.Mvvm.ComponentModel;
using PetCare.Models;
using PetCare.Repositories;

namespace PetCare.ViewModels;

public partial class MainViewModel : ObservableObject
{
    public UserRepository Users { get; }
    public OwnerRepository Owners { get; }

    [ObservableProperty] private object? current;

    public MainViewModel(UserRepository users, OwnerRepository owners)
    {
        Users = users;
        Owners = owners;
        ShowWelcome();
    }

    public void ShowWelcome() => Current = new WelcomeViewModel(this);
    public void ShowLogin() => Current = new LoginViewModel(this);
    public void ShowRegister() => Current = new RegisterViewModel(this);
    public void ShowHome(User user) => Current = new HomeViewModel(this, user);
}
