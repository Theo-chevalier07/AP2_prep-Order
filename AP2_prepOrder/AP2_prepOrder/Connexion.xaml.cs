using Microsoft.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;

namespace AP2_prepOrder
{
    /// <summary>
    /// Interaction logic for Connexion.xaml
    /// </summary>
    public partial class Connexion : UserControl
    {
        private readonly BDD BDD = new();

        public Connexion()
        {
            InitializeComponent();
        }
        private async void btn_connexion_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var user = await BDD.Authentification(tbIdentifiant.Text, tbMdp.Password);

                if (user is null)
                {
                    tbErreur.Visibility = Visibility.Visible;
                    tbErreur.Text = "Identifiant ou mot de passe incorrect.";
                    return;
                }
                else
                {
                    Session.Connecter(user);   // <- on mémorise l'utilisateur

                    if (user.Role == "Responsable")
                    {
                        MainWindow mainWindow = (MainWindow)Application.Current.MainWindow;
                        mainWindow.MainContent.Content = new Responsable();
                        return;
                    }
                    if (user.Role == "Préparateur")
                    {
                        MainWindow mainWindow = (MainWindow)Application.Current.MainWindow;
                        mainWindow.MainContent.Content = new Preparateur();
                        return;
                    }
                    if (user.Role == "Cariste")
                    {
                        MainWindow mainWindow = (MainWindow)Application.Current.MainWindow;
                        mainWindow.MainContent.Content = new Cariste();
                        return;
                    }
                }
            }
            catch (SqlException ex)
            {
                tbErreur.Visibility = Visibility.Visible;
                tbErreur.Text = $"Erreur SQL {ex.Number}";
            }
        }
    }
}
