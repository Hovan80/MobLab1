using Lab1.Database;
using System;
using System.IO;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace Lab1.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class AddBook : ContentPage
    {
        private MyDatabase database;

        public AddBook()
        {
            InitializeComponent();
            database = new MyDatabase(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "books.db3"));
        }

        private async void AddButton_Clicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(titleEntry.Text) ||
                string.IsNullOrWhiteSpace(authorEntry.Text))
            {
                await DisplayAlert("Ошибка", "Заполните обязательные поля (Название и Автор).", "OK");
                return;
            }

            if (!int.TryParse(pageCountEntry.Text, out int pageCount) || pageCount <= 0)
            {
                await DisplayAlert("Ошибка", "Введите корректное количество страниц.", "OK");
                return;
            }

            database.AddBook(
                titleEntry.Text,
                authorEntry.Text,
                genreEntry.Text,
                Int32.Parse(yearEntry.Text),
                pageCount
            );

            await DisplayAlert("Успешно", "Книга добавлена в каталог.", "OK");

            titleEntry.Text = "";
            authorEntry.Text = "";
            genreEntry.Text = "";
            yearEntry.Text = "";
            pageCountEntry.Text = "";
        }
    }
}
