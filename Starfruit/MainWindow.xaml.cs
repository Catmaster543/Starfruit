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
    public partial class MainWindow : Window
    {
        TabItem selectedTabItem;
        WebView2 currentWebView;

        public MainWindow()
        {
            InitializeComponent();

            WebView2 tabView = new WebView2();
            tabView.Source = new Uri("https://google.com");
            Default_TabItem.Tag = tabView;
            WebView_Grid.Children.Add(tabView);

            tabView.SourceChanged += WebView_SourceChanged;
            tabView.CoreWebView2InitializationCompleted += CoreWebView_InitCompleted;
            //tabView.CoreWebView2.FaviconChanged += Favicon_Changed;
            Default_TabItem.Tag = tabView;

            currentWebView = tabView;

            Root_Grid.Margin = new Thickness(SystemParameters.WindowNonClientFrameThickness.Bottom);
        }

        private void AddressBar_TextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                try
                {
                    if (AddressBar_TextBox.Text.Contains("https://") || AddressBar_TextBox.Text.Contains("http://"))
                    {
                        if (Uri.TryCreate(AddressBar_TextBox.Text, UriKind.Absolute, out Uri address))
                        {
                            currentWebView.Source = new Uri(AddressBar_TextBox.Text);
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
                            currentWebView.Source = new Uri("https://" + AddressBar_TextBox.Text);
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
                catch (Exception ex)
                {
                    ThrowUnknownSearch(AddressBar_TextBox.Text);
                }
            }
        }

        private void Search()
        {
            string escapedLink = Uri.EscapeDataString(AddressBar_TextBox.Text);
            currentWebView.Source = new Uri("https://google.com/search?q=" + escapedLink);
        }

        private void ThrowUnknownSearch(string targetAddress)
        {
            SearchError_Panel.Visibility = Visibility.Visible;
            SearchErrorTextBlock.Text = $"Unable to reach \"{targetAddress}\", are you sure there isn't a typo?";
            WebView_Grid.Visibility = Visibility.Collapsed;
        }

        private void DeThrowError()
        {
            SearchError_Panel.Visibility = Visibility.Collapsed;
            WebView_Grid.Visibility = Visibility.Visible;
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
            mainWindow.Title = currentWebView.CoreWebView2.DocumentTitle + " - Starfruit";
        }
        
        private void UpdateTexts()
        {
            AddressBar_TextBox.Text = currentWebView.Source.ToString();
        }

        private void CoreWebView_InitCompleted(object? sender, CoreWebView2InitializationCompletedEventArgs e)
        {
            currentWebView.CoreWebView2.HistoryChanged += CoreWebView_HistoryChanged;
            currentWebView.CoreWebView2.DocumentTitleChanged += CoreWebView_DocumentTitleChanged;
            mainWindow.Title = currentWebView.CoreWebView2.DocumentTitle + " - Starfruit";
        }

        private void CoreWebView_DocumentTitleChanged(object? sender, object e)
        {
            mainWindow.Title = currentWebView.CoreWebView2.DocumentTitle + " - Starfruit";
            selectedTabItem.Header = currentWebView.CoreWebView2.DocumentTitle;
        }

        private void Favicon_Changed(object? sender, object e)
        {
            
        }

        private void AddTab_ButtonClicked(object sender, RoutedEventArgs e)
        {
            TabItem tabItem = new TabItem();
            WebView2 tabView = new WebView2();
            tabView.Source = new Uri("https://google.com");
            tabItem.Tag = tabView;
            WebView_Grid.Children.Add(tabView);
            TabControl.Items.Add(tabItem);
            TabControl.SelectedItem = tabItem;
        }

        private void TabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (sender is not Button button)
            {
                if (currentWebView != null)
                {
                    currentWebView.Visibility = Visibility.Collapsed;
                }
                
                selectedTabItem = (TabItem)TabControl.SelectedItem;
                currentWebView = (WebView2)selectedTabItem.Tag;

                currentWebView.Visibility = Visibility.Visible;

                DeThrowError();

                if (currentWebView.CoreWebView2 != null)
                {
                    mainWindow.Title = currentWebView.CoreWebView2.DocumentTitle + " - Starfruit";
                }
                else
                {
                    currentWebView.CoreWebView2InitializationCompleted += CoreWebView_InitCompleted;
                }
                UpdateTexts();
            }
        }

        private void CloseTab_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            TabItem tabItem = button.TemplatedParent as TabItem;

            if (tabItem == selectedTabItem)
            {
                int currentIndex = TabControl.SelectedIndex;
                if (currentIndex - 1 >= 0 && TabControl.Items.Count > 1)
                {
                    WebView_Grid.Children.Remove(currentWebView);
                    TabControl.SelectedIndex = currentIndex - 1;
                    selectedTabItem = (TabItem)TabControl.Items[currentIndex - 1];
                    TabControl.Items.Remove(tabItem);
                }
                else if (currentIndex - 1 < 0 && TabControl.Items.Count > 1)
                {
                    WebView_Grid.Children.Remove(currentWebView);
                    TabControl.SelectedIndex = currentIndex + 1;
                    selectedTabItem = (TabItem)TabControl.Items[currentIndex + 1];
                    TabControl.Items.Remove(tabItem);
                }
                else
                {
                    mainWindow.Close();
                }
            }
            else
            {
                TabControl.Items.Remove(tabItem);
                WebView_Grid.Children.Remove((WebView2)tabItem.Tag);
            }
        }

        private void mainWindow_StateChanged(object sender, EventArgs e)
        {
            if (mainWindow.WindowState == WindowState.Maximized)
            {
                Thickness thickness = new Thickness(SystemParameters.WindowResizeBorderThickness.Bottom + 5);
                Root_Grid.Margin = thickness;
            }
            else
            {
                Root_Grid.Margin = new Thickness(SystemParameters.WindowNonClientFrameThickness.Bottom);
            }
        }

        private void MinimizeWindow_ButtonClick(object sender, RoutedEventArgs e)
        {
            mainWindow.WindowState = WindowState.Minimized;
        }

        private void WindowModeButton_Click(object sender, RoutedEventArgs e)
        {
            if (mainWindow.WindowState == WindowState.Maximized)
            {
                mainWindow.WindowState = WindowState.Normal;
            }
            else
            {
                mainWindow.WindowState = WindowState.Maximized;
            }
        }

        private void CloseWindow_ButtonClick(Object sender, RoutedEventArgs e)
        {
            mainWindow.Close();
        }
    }
}
