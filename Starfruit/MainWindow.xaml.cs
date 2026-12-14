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

            WebView.SourceChanged += WebView_SourceChanged;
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
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            WebView.GoBack();
        }

        private void ForwardButton_Click(object sender, RoutedEventArgs e)
        {
            WebView.GoForward();
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            WebView.Reload();
        }

        private void WebView_SourceChanged(object? sender, Microsoft.Web.WebView2.Core.CoreWebView2SourceChangedEventArgs e)
        {
            AddressBar_TextBox.Text = WebView.Source.ToString();
        }
    }
}