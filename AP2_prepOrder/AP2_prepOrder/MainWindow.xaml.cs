using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace AP2_prepOrder
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        // Configuration permettant de changer la couleur de la barre de titre
        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);
        private const int DWMWA_CAPTION_COLOR = 35;
        private const int DWMWA_TEXT_COLOR = 36;
        public MainWindow()
        {
            InitializeComponent();

            // Chargement de la couleur de la barre de titre
            SourceInitialized += (s, e) =>
            {
                IntPtr hwnd = new WindowInteropHelper(this).Handle;

                // Couleur firebrick
                int red = 0x002222B2;
                DwmSetWindowAttribute(hwnd, DWMWA_CAPTION_COLOR, ref red, sizeof(int));

                // Texte blanc
                int white = 0x00FFFFFF;
                DwmSetWindowAttribute(hwnd, DWMWA_TEXT_COLOR, ref white, sizeof(int));
            };

            var pageConnexion = new Connexion();

            MainContent.Content = pageConnexion;
        }
    }
}