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
    /// Interaction logic for ListeDemandes.xaml
    /// </summary>
    public partial class ListeDemandes : UserControl
    {
        private readonly BDD BDD = new();
        public ListeDemandes()
        {
            InitializeComponent();
        }

        private async void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            string nbDemandesOuvertes = await BDD.RecupererNbDemandesOuvertes();
            string nbDemandesTraitees = await BDD.RecupererNbDemandesTraitees();

            NbDemandesOuvertes.Text += nbDemandesOuvertes;
            NbDemandesTraitees.Text += nbDemandesTraitees;

            List<Demande> listeDemandes = await BDD.RecupererDemandesOuvertes();
            lv_demandes.ItemsSource = listeDemandes;
            List<Demande> listeDemandesTraitees = await BDD.RecupererDemandesTraitees();
            lv_demandes_traitees.ItemsSource = listeDemandesTraitees;
        }

        private async void lv_demandes_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            MessageBoxResult confirmation = MessageBox.Show("Confirmer que la palette a été déplacée et positionnée en zone de picking ?", "Confirmation", MessageBoxButton.OKCancel);
        }
    }
}
