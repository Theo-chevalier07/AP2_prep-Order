using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace AP2_prepOrder
{
    /// <summary>
    /// Interaction logic for Cariste.xaml
    /// </summary>
    public partial class Cariste : UserControl
    {
        private readonly BDD BDD = new();
        public Cariste()
        {
            InitializeComponent();
        }

        private async void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            List<Demande> listeDemandes = await BDD.RecupererDemandes();
            lv_demandes.ItemsSource = listeDemandes;
        }

        private async void lv_demandes_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            MessageBoxResult confirmation = MessageBox.Show("Confirmer que la palette a été déplacée et positionnée en zone de picking ?", "Confirmation", MessageBoxButton.OKCancel);
            if (confirmation.ToString() == "OK")
            {
                string codeStockage = "";

                // Pour la ligne actuellement sélectionnée :
                if (lv_demandes.SelectedItem is Demande laDemande)
                {
                    // Remplace "CodeStockage" par le nom exact de ta propriété C#
                    codeStockage = laDemande.CodeStockage;
                }

                int allee_num = codeStockage[1] + codeStockage[2];
                int etage_num = codeStockage[5] + codeStockage[6];
                int num = codeStockage[8] + codeStockage[9];

                if (codeStockage[1] == '0')
                {
                    allee_num = codeStockage[2];
                }
                
                if (codeStockage[1] == '0')
                {
                    allee_num = codeStockage[6];
                }
                
                if (codeStockage[1] == '0')
                {
                    allee_num = codeStockage[9];
                }

                int requete = await BDD.DeplacerPalette(allee_num, etage_num, num);
                if (requete > 0)
                {

                    MessageBox.Show("La requête a bien été effectuée.");
                    lv_demandes.Items.Remove(lv_demandes.SelectedIndex);

                }
                else
                {
                    MessageBox.Show("Une erreur a eu lieu pendant l'exécution de la requête.");
                }

            }
        }

        private void btn_back_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = (MainWindow)Application.Current.MainWindow;
            mainWindow.MainContent.Content = new Connexion();
            return;
        }
    }
}
