using BL;
using Entities;
using System.Windows;

namespace UI_WPF_N
{
    public partial class MainWindow : Window
    {
        private readonly LibraryBookBL _bl = new();

        public MainWindow()
        {
            InitializeComponent();
            LoadBooks();
        }

        private void LoadBooks()
        {
            BooksGrid.ItemsSource = _bl.GetAll();
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            LoadBooks();
        }

        private void AddBook_Click(object sender, RoutedEventArgs e)
        {
            var addWindow = new AddBookWindow();
            if (addWindow.ShowDialog() == true)
            {
                LoadBooks();
            }
        }
    }
}