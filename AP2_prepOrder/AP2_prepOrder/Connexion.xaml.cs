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
                UtilisateurConnecte? user = await BDD.Authentification(tbIdentifiant.Text, tbMdp.Password);

                if (user is null)
                {
                    tbErreur.Visibility = Visibility.Visible;
                    tbErreur.Text = "Identifiant ou mot de passe incorrect.";
                    return;
                }

                string nomComplet = $"{user.Prenom} {user.Nom}".Trim();
                Session.Connecter(user);

                if (user.Role == "Responsable")
                {
                    OuvrirMenuMdi(user.Id, nomComplet, "Responsable");
                    return;
                }

                if (user.Role == "Préparateur" || user.Role == "Preparateur")
                {
                    OuvrirMenuMdi(user.Id, nomComplet, "Preparateur");
                    return;
                }

                if (user.Role == "Cariste")
                {
                    OuvrirMenuMdi(user.Id, nomComplet, "Cariste");
                    return;
                }

                tbErreur.Visibility = Visibility.Visible;
                tbErreur.Text = $"Rôle non reconnu : {user.Role}";
            }
            catch (SqlException ex)
            {
                tbErreur.Visibility = Visibility.Visible;
                tbErreur.Text = $"Erreur SQL {ex.Number}";
            }
        }

        private void OuvrirMenuMdi(int utilisateurId, string nomComplet, string role)
        {
            ZoneMDI menuMdi = new ZoneMDI();
            menuMdi.InitialiserSession(utilisateurId, nomComplet, role);

            if (Window.GetWindow(this) is Window fenetreParente)
            {
                fenetreParente.WindowState = WindowState.Maximized;
                fenetreParente.Content = menuMdi;
            }
            else if (Parent is Panel panelParent)
            {
                panelParent.Children.Clear();
                panelParent.Children.Add(menuMdi);
            }
            else if (Parent is ContentControl contentControlParent)
            {
                contentControlParent.Content = menuMdi;
            }
        }
    }
}