using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.Wpf;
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
        CoreWebView2 coreWebView;
        TabItem selectedTabItem;
        CoreWebView2 currentCoreWebView;
        WebView2 currentWebView;

        public MainWindow()
        {
            InitializeComponent();

            WebView.SourceChanged += WebView_SourceChanged;
            WebView.CoreWebView2InitializationCompleted += CoreWebView_InitCompleted;

            currentWebView = WebView;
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
                        currentWebView.Source = new Uri(escapedLink);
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
                        currentWebView.Source = new Uri("https://" + escapedLink);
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
                        currentWebView.Source = address;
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
            currentWebView.Source = new Uri("https://google.com/search?q=" + escapedLink);
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            currentWebView.GoBack();
        }

        private void ForwardButton_Click(object sender, RoutedEventArgs e)
        {
            currentWebView.GoForward();
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            currentWebView.Reload();
        }

        private void CoreWebView_HistoryChanged(object? sender, object e)
        {
            if (currentWebView.CanGoBack)
            {
                BackButton.IsEnabled = true;
            }
            else
            {
                BackButton.IsEnabled = false;
            }
            if (currentWebView.CanGoForward)
            {
                ForwardButton.IsEnabled = true;
            }
            else
            {
                ForwardButton.IsEnabled = false;
            }
        }

        private void WebView_SourceChanged(object? sender, CoreWebView2SourceChangedEventArgs e)
        {
            AddressBar_TextBox.Text = currentWebView.Source.ToString();
            mainWindow.Title = currentCoreWebView.DocumentTitle;
        }

        private void UpdateTexts()
        {
            AddressBar_TextBox.Text = currentWebView.Source.ToString();
            /*if (currentCoreWebView != null)
            {
                mainWindow.Title = currentCoreWebView.DocumentTitle;
            }
            */
        }

        private void CoreWebView_InitCompleted(object? sender, CoreWebView2InitializationCompletedEventArgs e)
        {
            currentCoreWebView = currentWebView.CoreWebView2;
            currentCoreWebView.HistoryChanged += CoreWebView_HistoryChanged;
            currentCoreWebView.DocumentTitleChanged += CoreWebView_DocumentTitleChanged;
            mainWindow.Title = currentCoreWebView.DocumentTitle;
        }

        private void CoreWebView_DocumentTitleChanged(object? sender, object e)
        {
            mainWindow.Title = currentCoreWebView.DocumentTitle;
        }

        private void AddTab_ButtonClicked(object sender, RoutedEventArgs e)
        {
            TabItem tabItem = new TabItem();
            WebView2 tabView = new WebView2();
            tabView.Source = new Uri("https://google.com");
            tabItem.Content = tabView;
            TabControl.Items.Add(tabItem);
            TabControl.SelectedItem = tabItem;
        }

        private void TabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (sender is not Button button)
            {
                selectedTabItem = (TabItem)TabControl.SelectedItem;
                currentWebView = (WebView2)selectedTabItem.Content;
                if (currentCoreWebView != null)
                {
                    currentCoreWebView = currentWebView.CoreWebView2;
                }
                else
                {
                    currentWebView.CoreWebView2InitializationCompleted += CoreWebView_InitCompleted;
                }
                UpdateTexts();
            }
        }
    }
}
