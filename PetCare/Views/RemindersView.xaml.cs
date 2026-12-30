using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using PetCare.ViewModels;

namespace PetCare.Views;

public partial class RemindersView : UserControl
{
    public RemindersView() => InitializeComponent();

    private void Copy_Click(object sender, RoutedEventArgs e)
    {
        var button = (Button)sender;
        var reminder = (ReminderItem)button.DataContext;
        try
        {
            Clipboard.SetText(reminder.Message);
            button.Content = "Message copié ✓";
        }
        catch (ExternalException)
        {
            button.Content = "Échec, réessayez";
        }
    }
}