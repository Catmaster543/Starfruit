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

namespace Starfruit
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

        private void AddressBar_TextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                if (AddressBar_TextBox.Text.Contains("https://") || AddressBar_TextBox.Text.Contains("http://"))
                {
                    if (Uri.TryCreate(AddressBar_TextBox.Text, UriKind.Absolute, out Uri address))
                    {
                        string escapedLink = Uri.EscapeDataString(AddressBar_TextBox.Text);
                        WebView.Source = new Uri(escapedLink);
                        AddressBar_TextBox.Text = WebView.Source.ToString();
                    }
                    else
                    {
                        Search();
                    }
                }
                else if (AddressBar_TextBox.Text.Contains("."))
                {
                    if (Uri.TryCreate("https://" + AddressBar_TextBox.Text, UriKind.Absolute, out Uri address))
                    {
                        string escapedLink = Uri.EscapeDataString(AddressBar_TextBox.Text);
                        WebView.Source = new Uri("https://" + escapedLink);
                        AddressBar_TextBox.Text = WebView.Source.ToString();
                    }
                    else
                    {
                        Search();
                    }
                }
                else if (AddressBar_TextBox.Text.ToLower().Contains("localhost"))
                {
                    if (Uri.TryCreate(AddressBar_TextBox.Text, UriKind.Absolute, out Uri address))
                    {
                        WebView.Source = address;
                        AddressBar_TextBox.Text = WebView.Source.ToString();
                    }
                    else
                    {
                        Search();
                    }
                }
                else
                {
                    Search();
                }
            }
        }

        private void Search()
        {
            string escapedLink = Uri.EscapeDataString(AddressBar_TextBox.Text);
            WebView.Source = new Uri("https://google.com/search?q=" + escapedLink);
            AddressBar_TextBox.Text = WebView.Source.ToString();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            WebView.GoBack();
        }

        private void ForwardButton_Click(object sender, RoutedEventArgs e)
        {
            WebView.GoForward();
        }
    }
}