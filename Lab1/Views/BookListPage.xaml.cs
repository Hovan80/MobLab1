using Lab1.Database;
using Lab1.Models;
using SQLite;
using System;
using System.IO;
using System.Xml.Linq;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace Lab1.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class BookListPage : ContentPage
    {
        private MyDatabase _connection;
        public BookListPage()
        {
            InitializeComponent();
            _connection = new MyDatabase(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "books.db3"));
            LoadBooks();
        }

        private void LoadBooks()
        {
            bookList.ItemsSource = _connection.AllBooks();
        }

        private void SearchChanged(object sender, TextChangedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(e.NewTextValue))
            {
                LoadBooks();
            }
            else
            {
                var searchResults = _connection.SearchBooks(e.NewTextValue);
                bookList.ItemsSource = searchResults;
            }
        }

        private async void DeleteButton_Clicked(object sender, EventArgs e)
        {
            Books selectedBook = bookList.SelectedItem as Books;
            if (selectedBook == null)
            {
                await DisplayAlert("Ошибка", "Пожалуйста, выберите книгу для удаления.", "OK");
                return;
            }

            _connection.DeleteBook(selectedBook.ID);
            LoadBooks();
            await DisplayAlert("Успешно", "Книга удалена из каталога.", "OK");
        }

        private void UpdateButton_Clicked(object sender, EventArgs e)
        {
            LoadBooks();
        }

        private async void DeleteAllButton_Clicked(object sender, EventArgs e)
        {
            bool ok = await DisplayAlert("Подтверждение", "Удалить ВСЕ книги?", "Да", "Нет");
            if (!ok) return;

            _connection.DeleteAll();
            LoadBooks();
        }

        private async void EditButton_Clicked(object sender, EventArgs e)
        {
            Books selectedBook = bookList.SelectedItem as Books;
            if (selectedBook == null)
            {
                await DisplayAlert("Ошибка", "Выберите книгу для редактирования.", "OK");
                return;
            }

            await Shell.Current.Navigation.PushAsync(new EditBookPage(selectedBook));

        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            LoadBooks();
        }

    }
}