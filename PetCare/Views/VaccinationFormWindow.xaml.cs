using System.Windows;
using PetCare.ViewModels;

namespace PetCare.Views;

public partial class VaccinationFormWindow : Window
{
    public VaccinationFormWindow(VaccinationFormViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
        Owner = Application.Current.MainWindow;
        viewModel.Saved += () => DialogResult = true;
    }
}