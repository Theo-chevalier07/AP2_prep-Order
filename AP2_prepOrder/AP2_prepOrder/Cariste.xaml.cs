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
        public Cariste()
        {
            InitializeComponent();
        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            MenuItem? item = sender as MenuItem;

            if (item != null)
            {
                if (item.Header.ToString() == "Demandes")
                {
                    ContentArea.Content = new ListeDemandes();
                }
                if (item.Header.ToString() == "Confirmer stockage")
                {
                    ContentArea.Content = new ConfirmerStockageControl();
                }
                if (item.Header.ToString() == "Stockage hauteur")
                {
                    ContentArea.Content = new StockageHauteurControl();
                }
                if (item.Header.ToString() == "Déconnexion")
                {
                    MainWindow mainWindow = (MainWindow)Application.Current.MainWindow;
                    mainWindow.MainContent.Content = new Connexion();
                    return;
                }
            }
        }
    }
}
