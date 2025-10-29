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

namespace WpfApp3
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public int Liczba;
        //public var l;

        public MainWindow()
        {
            InitializeComponent();

        }
        private void Label_Loaded(object sender, RoutedEventArgs e)
        {


        }
        private void celsius(object sender, RoutedEventArgs e)
        {
            if (X.Text != String.Empty)
            {
                Liczba = Int32.Parse(X.Text.ToString());
            }
            int wynik = (Liczba - 32) * 5 / 9;
            label.Content = wynik;
        }

        private void fahrenheit(object sender, RoutedEventArgs e)
        {
            if (X.Text != String.Empty)
            {
                Liczba = Int32.Parse(X.Text.ToString());
            }
            int wynik = Liczba  * 9 / 5 + 32;
            label.Content = wynik;
        }

        private void X_TextChanged(object sender, TextChangedEventArgs e)
        {
          
        }
    }
}