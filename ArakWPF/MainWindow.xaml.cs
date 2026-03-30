using ArakCLI;
using System.IO;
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

namespace ArakWPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            Program.Beolvasas();
            dtgAdatok.ItemsSource = Program.arak;
            
        }

        private void dtgAdatok_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dtgAdatok.SelectedIndex > -1)
            {
                lbTermekNev.Content = Program.arak[dtgAdatok.SelectedIndex].Megnevezes;
                pbValtozas.Value = Program.arak[dtgAdatok.SelectedIndex].Valtozas();
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (dtgAdatok.SelectedIndex > -1)
            {
                Program.arak.RemoveAt(dtgAdatok.SelectedIndex);
                dtgAdatok.ItemsSource = null;
                dtgAdatok.ItemsSource = Program.arak;
                lbTermekNev.Content = "Termék";
                pbValtozas.Value = 0;
            }
            else
            {
                MessageBox.Show("Nincs kijelölt elem!", "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            try
            {
                StreamWriter sw = new StreamWriter("Termekek.txt");
                foreach (var item in Program.arak)
                {
                    sw.WriteLine(item.Megnevezes + " ==> " + ((item.Valtozas() >= 0) ? "+" + item.Valtozas() : "-" + (item.Valtozas() * -1)));
                }
                sw.Close();
                MessageBox.Show("Sikeres mentés", "Információ", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
            
        }
    }
}