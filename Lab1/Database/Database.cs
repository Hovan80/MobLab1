using Lab1.Models;
using SQLite;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace Lab1.Database
{
    public class MyDatabase
    {
        private SQLiteConnection _connection;

        public MyDatabase(string dbPath)
        {
            _connection = new SQLiteConnection(dbPath);
            _connection.CreateTable<Books>();
        }

        public List<Books> AllBooks()
        {
            return _connection.Table<Books>().OrderBy(b => b.ID).ToList();
        }

        public List<Books> SearchBooks(string search)
        {
            if (string.IsNullOrWhiteSpace(search))
                return AllBooks();

            search = search.Trim();
            string like = $"%{search}%";

            bool isNumber = int.TryParse(search, out int num);

            if (isNumber)
            {
                return _connection.Query<Books>(
                        @"SELECT * FROM MyData
                          WHERE ID = ?
                             OR PageCount = ?
                             OR Year LIKE ? COLLATE NOCASE
                             OR Title LIKE ? COLLATE NOCASE
                             OR Author LIKE ? COLLATE NOCASE
                             OR Genre LIKE ? COLLATE NOCASE
                          ORDER BY ID",
                        num, num, like, like, like, like);
            }

            return _connection.Query<Books>(
                    @"SELECT * FROM MyData
                      WHERE Title LIKE ? COLLATE NOCASE
                         OR Author LIKE ? COLLATE NOCASE
                         OR Genre LIKE ? COLLATE NOCASE
                         OR Year LIKE ? COLLATE NOCASE
                      ORDER BY ID",
                    like, like, like, like);
        }

        public void AddBook(string title, string author, string genre, int year, int pageCount)
        {
            Books newBook = new Books
            {
                Title = title,
                Author = author,
                Genre = genre,
                Year = year,
                PageCount = pageCount
            };
            _connection.Insert(newBook);
        }
        public void UpdateBook(Books book)
        {
            _connection.Update(book);
        }

        public void DeleteBook(int id)
        {
            _connection.Delete<Books>(id);
        }

        public void DeleteAll()
        {
            _connection.DeleteAll<Books>();
        }
    }
}
