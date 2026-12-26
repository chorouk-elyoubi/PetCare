using System.Globalization;
using System.IO;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Win32;
using PetCare.Models;
using System.Windows;

namespace PetCare.ViewModels;

public partial class AnimalFormViewModel : ObservableObject
{
    private readonly MainViewModel _main;
    private readonly Animal _animal;

    public event Action? Saved;
    public List<Owner> Owners { get; }
    public List<string> SpeciesList { get; } = ["Chien", "Chat", "Autre"];
    public List<string> Sexes { get; } = ["Mâle", "Femelle"];

    [ObservableProperty] private Owner? selectedOwner;
    [ObservableProperty] private string name;
    [ObservableProperty] private string species;
    [ObservableProperty] private string breed;
    [ObservableProperty] private string sex;
    [ObservableProperty] private DateTime? birthDate;
    [ObservableProperty] private string weight;
    [ObservableProperty] private string? photoPath;
    [ObservableProperty] private string error = "";

    public AnimalFormViewModel(MainViewModel main, Animal? animal = null)
    {
        _main = main;
        _animal = animal ?? new Animal();
        Owners = main.Owners.GetAll();
        selectedOwner = Owners.FirstOrDefault(o => o.Id == _animal.OwnerId);
        name = _animal.Name;
        species = _animal.Species;
        breed = _animal.Breed;
        sex = _animal.Sex;
        birthDate = animal?.BirthDate;
        weight = animal is null ? "" : animal.Weight.ToString();
        photoPath = _animal.PhotoPath;
    }

    [RelayCommand]
    private void ChoosePhoto()
    {
        var dialog = new OpenFileDialog { Filter = "Images|*.jpg;*.jpeg;*.png" };
        if (dialog.ShowDialog() == true) PhotoPath = dialog.FileName;
    }

    [RelayCommand]
    private void Save()
    {
        bool okWeight = double.TryParse(Weight.Replace(',', '.'), NumberStyles.Float,
            CultureInfo.InvariantCulture, out double kg) && kg > 0;

        if (SelectedOwner is null || string.IsNullOrWhiteSpace(Name)
            || string.IsNullOrEmpty(Species) || string.IsNullOrEmpty(Sex))
            Error = "Remplissez le propriétaire, le nom, l'espèce et le sexe.";
        else if (BirthDate is null || BirthDate > DateTime.Today)
            Error = "Choisissez une date de naissance valide.";
        else if (!okWeight)
            Error = "Saisissez un poids valide.";
        else
        {
            _animal.OwnerId = SelectedOwner.Id;
            _animal.Name = Name.Trim();
            _animal.Species = Species;
            _animal.Breed = Breed.Trim();
            _animal.Sex = Sex;
            _animal.BirthDate = BirthDate.Value;
            _animal.Weight = kg;
            _animal.PhotoPath = CopyPhoto(PhotoPath);

            if (_animal.Id == 0) _main.Animals.Add(_animal);
            else _main.Animals.Update(_animal);
            Saved?.Invoke();
        }
    }

    private string? CopyPhoto(string? source)
    {
        if (source is null || source == _animal.PhotoPath) return source;
        string folder = Path.Combine(Environment.GetFolderPath(
            Environment.SpecialFolder.LocalApplicationData), "PetCare", "photos");
        Directory.CreateDirectory(folder);
        string target = Path.Combine(folder, Guid.NewGuid() + Path.GetExtension(source));
        File.Copy(source, target);
        return target;
    }
}