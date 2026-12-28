using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;

namespace PetCare.Views;

public partial class AppointmentsView : UserControl
{
    public AppointmentsView() => InitializeComponent();

    // Le calendrier WPF garde la souris après un clic : on la libère
    private void Calendar_PreviewMouseUp(object sender, MouseButtonEventArgs e)
    {
        if (Mouse.Captured is CalendarItem) Mouse.Capture(null);
    }
}
