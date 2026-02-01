using DemoKinoteatr.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
    /// Логика взаимодействия для SeansWindow.xaml
    /// </summary>
    public partial class SeansWindow : Window
    {
        DemoContextKinoteatr db = new DemoContextKinoteatr();
        ObservableCollection<Sean> seans = new ObservableCollection<Sean>();
        public SeansWindow()
        {
            InitializeComponent();
            db.Seans.Include(o => o.Film)
                .Include(u => u.Zal)
                .Load();
            seans = db.Seans.Local.ToObservableCollection();
            SeansList.ItemsSource = seans;
        }

        private void AddSeanse_Click(object sender, RoutedEventArgs e)
        {
            Sean o = new Sean();
            AddSeans w = new AddSeans();

            w.ListFilm.ItemsSource = db.Films.ToList();
            w.ListZal.ItemsSource = db.Zals.ToList();
           
            w.DataContext = o;
            if (w.ShowDialog() == true)
            {
                try
                {
                    seans.Add(o);
                    db.SaveChanges();

                    MessageBox.Show("Объект успешно добавлен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при сохранении:\n{ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void StackPanel_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if ((sender as StackPanel).DataContext is Sean o)
            {
                AddSeans w = new AddSeans();
                w.ListFilm.ItemsSource = db.Films.ToList();
                w.ListZal.ItemsSource = db.Zals.ToList();
                

                w.DataContext = o;
                w.ShowDialog();
                try
                {

                    if (string.IsNullOrWhiteSpace(o.Status_seance) || string.IsNullOrWhiteSpace(o.Format))
                    {
                        MessageBox.Show("Некорректный ввод: поле не может быть пустым.", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    db.SaveChanges();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при сохранении данных:\n{ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }

       
    }
}
