using Avalonia.Controls;
using Avalonia.Interactivity;

namespace Homework1_AboutMe
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        public void MyButton_Click(object? sender, RoutedEventArgs e)
        {
            SecretText.IsVisible = true;
        }
        public void Exit(object? sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}