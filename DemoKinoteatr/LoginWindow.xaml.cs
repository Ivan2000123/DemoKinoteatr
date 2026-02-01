using DemoKinoteatr.Models;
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
    /// Логика взаимодействия для LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            DemoContextKinoteatr db = new DemoContextKinoteatr();

            User user = db.Users.FirstOrDefault(u =>
                        u.Login == txtLogin.Text
                        && u.Password == txtPass.Text);

            // Если пользователь не найден — выводим сообщение об ошибке и выходим из метода
            if (user == null)
            {
                MessageBox.Show("Ошибка в логине/пароле!");
                return;
            }


            LoginUser.name = user.UserName;
            LoginUser.role = user.Role;


            MainWindow w = new MainWindow();

            w.Show();
            this.Close();
        }
    }
}
