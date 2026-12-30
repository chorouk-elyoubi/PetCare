using CommunityToolkit.Mvvm.Input;
using PetCare.Models;

namespace PetCare.ViewModels;

public record MyAnimalItem(Animal Animal, string Details)
{
    public string Initials => string.Concat(Animal.Name.Split(' ', StringSplitOptions.RemoveEmptyEntries)
        .Take(2)
        .Select(part => char.ToUpperInvariant(part[0])));
}

// Le propriétaire consulte seulement ses animaux, sans modifier
public partial class MyAnimalsViewModel
{
    private readonly MainViewModel _main;
    private readonly User _user;
    private readonly Action<object> _show;

    public List<MyAnimalItem> Items { get; } = [];
    public bool IsEmpty => Items.Count == 0;

    public MyAnimalsViewModel(MainViewModel main, User user, Action<object> show)
    {
        _main = main;
        _user = user;
        _show = show;

        var owner = main.Owners.GetByEmail(user.Email);
        if (owner is null) return;

        Items = main.Animals.GetByOwner(owner.Id)
            .Select(a => new MyAnimalItem(a,
                $"{a.Species} · {a.Breed} · {new AnimalDetailViewModel(main, a, () => { }, false).Age}"))
            .ToList();
    }

    [RelayCommand]
    private void Open(MyAnimalItem item) => _show(new AnimalDetailViewModel(
        _main, item.Animal, () => _show(new MyAnimalsViewModel(_main, _user, _show)), false));
}
