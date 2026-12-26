using System.Windows;
using PetCare.ViewModels;

namespace PetCare.Views;

public partial class AnimalFormWindow : Window
{
    public AnimalFormWindow(AnimalFormViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
        Owner = Application.Current.MainWindow;
        viewModel.Saved += () => DialogResult = true;
    }
}