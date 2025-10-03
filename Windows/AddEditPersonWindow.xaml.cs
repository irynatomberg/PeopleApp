using System.Windows;
using PeopleApp.Models;

namespace PeopleApp
{
    public partial class AddEditPersonWindow : Window
    {
        public Person Result { get; private set; }

        public AddEditPersonWindow(Person? initial = null)
        {
            InitializeComponent();

            if (initial is Person p)
            {
                tbName.Text = p.Name;
                tbAge.Text = p.Age.ToString();
            }
        }

        private void Ok_Click(object sender, RoutedEventArgs e)
        {
            Result = new Person
            {
                Name = tbName.Text.Trim(),
                Age = int.Parse(tbAge.Text.Trim())
            };

            DialogResult = true;
        }
    }
}
