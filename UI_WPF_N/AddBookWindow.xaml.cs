using BL;
using DAL;
using Entities;
using System;
using System.Windows;

namespace UI_WPF_N
{
    public partial class AddBookWindow : Window
    {
        private readonly LibraryBookBL _bl = new();

        public AddBookWindow()
        {
            InitializeComponent();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TitleBox.Text))
            {
                MessageBox.Show("חובה להזין שם ספר.");
                return;
            }

            if (!int.TryParse(PagesBox.Text, out int pages))
            {
                MessageBox.Show("מספר עמודים חייב להיות מספר.");
                return;
            }

            if (!int.TryParse(SubjectIdBox.Text, out int subjectId))
            {
                MessageBox.Show("קוד נושא חייב להיות מספר.");
                return;
            }

            try
            {
                var book = new LibraryBook
                {
                    Title = TitleBox.Text.Trim(),
                    Author = AuthorBox.Text.Trim(),
                    PageCont = pages,
                    Notes = string.IsNullOrWhiteSpace(NotesBox.Text) ? null : NotesBox.Text.Trim(),
                    LibrarySubjectId = subjectId
                };

                _bl.AddNew(book);
                MessageBox.Show("הספר נוסף בהצלחה!");
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("שגיאה בשמירה: " + (ex.InnerException?.Message ?? ex.Message));
            }
        }
    }
}