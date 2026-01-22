using Lab1.Database;
using Lab1.Models;
using System;
using System.IO;
using Xamarin.Forms;

namespace Lab1.Views
{
    public partial class EditBookPage : ContentPage
    {
        private readonly MyDatabase _connection;
        private readonly Books book;

        public EditBookPage(Books bookToEdit)
        {
            InitializeComponent();

            _connection = new MyDatabase(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "books.db3"));
            book = bookToEdit;

            titleEntry.Text = book.Title;
            authorEntry.Text = book.Author;
            genreEntry.Text = book.Genre;
            yearEntry.Text = book.Year.ToString();
            pageCountEntry.Text = book.PageCount.ToString();
        }

        private async void SaveButton_Clicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(titleEntry.Text) || string.IsNullOrWhiteSpace(authorEntry.Text))
            {
                await DisplayAlert("Ошибка", "Заполните обязательные поля (Название и Автор).", "OK");
                return;
            }

            if (!int.TryParse(pageCountEntry.Text, out int pageCount) || pageCount <= 0)
            {
                await DisplayAlert("Ошибка", "Введите корректное количество страниц.", "OK");
                return;
            }

            book.Title = titleEntry.Text;
            book.Author = authorEntry.Text;
            book.Genre = genreEntry.Text;
            book.Year = Int32.Parse(yearEntry.Text);
            book.PageCount = pageCount;

            _connection.UpdateBook(book);

            await DisplayAlert("Успешно", "Книга обновлена.", "OK");
            await Navigation.PopAsync();
        }

        private async void CancelButton_Clicked(object sender, EventArgs e)
        {
            await Shell.Current.Navigation.PopAsync();
        }
    }
}
