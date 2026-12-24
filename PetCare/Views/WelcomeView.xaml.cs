using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace PetCare.Views;

public partial class WelcomeView : UserControl
{
    public WelcomeView()
    {
        InitializeComponent();
        Load(Chien, "chien.png");
        Load(Chat, "chat.png");
    }

    // Si l'image n'est pas encore ajoutée, le cercle garde sa couleur
    private static void Load(Ellipse circle, string file)
    {
        try
        {
            var image = new BitmapImage(new Uri($"pack://application:,,,/Assets/{file}"));
            circle.Fill = new ImageBrush(image) { Stretch = Stretch.UniformToFill };
        }
        catch (System.IO.IOException) { }
    }
}
