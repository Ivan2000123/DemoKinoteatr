using DemoKinoteatr.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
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

namespace DemoKinoteatr
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        DemoContextKinoteatr db = new DemoContextKinoteatr();
        ObservableCollection<Film> films = new ObservableCollection<Film>();
        public MainWindow()
        {
            InitializeComponent();
            db.Films.Load();
            films = db.Films.Local.ToObservableCollection();
            ListFilm.ItemsSource = films;

            List<string> voz = new List<string>();
            voz.Add("Все возраста");
            voz.Add("16+");
            voz.Add("12+");
            voz.Add("18+");
            ListVozrast.ItemsSource = voz;
            ListVozrast.SelectedIndex = 0;

            txtUser.Text = LoginUser.name + "\n" + LoginUser.role;


            if (LoginUser.role == "Зритель")
            {
                NoUser.Visibility = Visibility.Collapsed;  // Правильное имя элемента с заглавной 'Z'
                this.Height = 500;                           // Корректно меняем высоту окна
            }
            else if (LoginUser.role == "Менеджер")          // Лучше использовать else if для исключения двойных проверок
            {
                NoManager.Visibility = Visibility.Collapsed;
            }
        }

        private void AddFilm_Click(object sender, RoutedEventArgs e)
        {
            Film p = new Film();
            AddFilm w = new AddFilm();
            w.DataContext = p;

            if (w.ShowDialog() == true)
            {
                try
                {
                    films.Add(p);
                    db.SaveChanges();

                    MessageBox.Show("Объект успешно добавлен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                   MessageBox.Show($"Ошибка при сохранении:\n{ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void EditStackPanel_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if ((sender as StackPanel).DataContext is Film p)
            {
                AddFilm w = new AddFilm();
                w.DataContext = p;
                w.ShowDialog();
                try
                {

                    if (string.IsNullOrWhiteSpace(p.FilmName) || string.IsNullOrWhiteSpace(p.Genre) || string.IsNullOrWhiteSpace(p.Director))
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

        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (txtSearch.Text == "")
            {
                ListFilm.ItemsSource = films;
            }
            var List = films.Where(
                p => p.FilmName.Contains(txtSearch.Text, StringComparison.OrdinalIgnoreCase) ||
                p.Genre.Contains(txtSearch.Text, StringComparison.OrdinalIgnoreCase) ||
                p.Director.Contains(txtSearch.Text, StringComparison.OrdinalIgnoreCase)
                ).ToList();
            ListFilm.ItemsSource = List;
        }

        private void Vozrastanie_Click(object sender, RoutedEventArgs e)
        {
            films = new ObservableCollection<Film>(films.OrderBy(p => p.Prodolzhitelnost));
            ListFilm.ItemsSource = films;
        }

        private void Ubvanie_Click(object sender, RoutedEventArgs e)
        {
            films = new ObservableCollection<Film>(films.OrderByDescending(p => p.Prodolzhitelnost));
            ListFilm.ItemsSource = films;
        }

        private void ListVozrast_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ListVozrast.SelectedItem.ToString() == "Все возраста")
            {
                ListFilm.ItemsSource = films;
                return;
            }

            // Фильтруем товары по выбранной категории
            var list = films.Where(p =>
                p.Vozrast == ListVozrast.SelectedItem.ToString()).ToList();

            // Отображаем результат фильтрации
            ListFilm.ItemsSource = list;
        }

        private void Seans_Click(object sender, RoutedEventArgs e)
        {
            SeansWindow w = new SeansWindow();
            w.ShowDialog();
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}