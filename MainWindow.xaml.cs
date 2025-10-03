using PeopleApp.Models;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace PeopleApp
{
    public partial class MainWindow : Window
    {
        private List<Person> _people = new List<Person> { new Person("Iryna", 24), new Person("Yevhenii", 23) };

        public MainWindow()
        {
            InitializeComponent();
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            var data = _people;

            if (!string.IsNullOrWhiteSpace(tbSearch.Text))
                data = data.Where(p => p.Name.Contains(tbSearch.Text.Trim(),
                           System.StringComparison.OrdinalIgnoreCase)).ToList();

            if (chkSort.IsChecked == true)
                data = data.OrderBy(p => p.Age).ToList();

            dg.ItemsSource = null;
            dg.ItemsSource = data;
            txtStatus.Text = $"Kokku: {data.Count}";
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            var win = new AddEditPersonWindow();
            if (win.ShowDialog() == true)
            {
                _people.Add(win.Result);
                RefreshGrid();
            }
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (dg.SelectedItem is Person p)
            {
                var win = new AddEditPersonWindow(p);
                if (win.ShowDialog() == true)
                {
                    var index = _people.IndexOf(p);
                    if (index >= 0)
                        _people[index] = win.Result;
                    RefreshGrid();
                }
            }
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (dg.SelectedItem is Person p)
            {
                if (MessageBox.Show($"Kustuta {p.Name}?", "Kinnitus",
                    MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    _people.Remove(p);
                    RefreshGrid();
                }
            }
        }

        private void tbSearch_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
            => RefreshGrid();

        private void chkSort_Checked(object sender, RoutedEventArgs e)
            => RefreshGrid();
    }
}
