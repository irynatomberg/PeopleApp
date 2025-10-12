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
            // checking age
            if (!int.TryParse(tbAge.Text.Trim(), out int age) || age <= 0)
            {
                MessageBox.Show("Palun kirjuta korrektne vanus!(Rohkem, kui 0)",
                    "VIGA", MessageBoxButton.OK, MessageBoxImage.Error);
                return; // dnt continue if error
            }

            // create obj if evrything is ok
            Result = new Person
            {
                Name = tbName.Text.Trim(),
                Age = age
            };

            DialogResult = true;
        }
    }
}
