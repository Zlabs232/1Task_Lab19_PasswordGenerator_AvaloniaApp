using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Input.Platform;
using System;
using System.Linq;
using System.Text;

namespace _1Task_Lab19_PasswordGenerator_AvaloniaApp
{
    public partial class MainWindow : Window
    {
        Random random = new Random();
        public MainWindow()
        {
            InitializeComponent();

            GenerateButton.Click += GenerateButton_Click;
            CopyButton.Click += CopyButton_Click;
        }

        private void GenerateButton_Click(object sender, RoutedEventArgs e)
        {
            int length = Convert.ToInt32(LengthComboBox.SelectedItem);

            string chars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ";
            if(NumbersCheckBox.IsChecked == true)
                chars += "0123456789";
            
            if(SpecialSymbolsCheckBox.IsChecked == true)
                chars += "!@#$%^&*()_+-=[]{};:,.<>/?";

            string password = "";

            for(int i = 0; i < length; i++)
            {
                password += chars[random.Next(chars.Length)];   
            }

            PasswordBox.Text = password;
        }

        private void CopyButton_Click(object? sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(PasswordBox.Text))
            {
                var clipboard = TopLevel.GetTopLevel(this)?.Clipboard; //достпу к буферу
                clipboard?.SetTextAsync(PasswordBox.Text); //копирка
            }
        }

    }
}
