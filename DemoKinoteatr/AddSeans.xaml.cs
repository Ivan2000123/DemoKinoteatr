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
using System.Windows.Shapes;

namespace DemoKinoteatr
{
    /// <summary>
    /// Логика взаимодействия для AddSeans.xaml
    /// </summary>
    public partial class AddSeans : Window
    {
        public AddSeans()
        {
            InitializeComponent();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            DialogResult= true;
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
