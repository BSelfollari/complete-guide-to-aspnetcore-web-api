using my_books.Data.Models;
using my_books.Data.ViewModels;
using System.Collections.Generic;

namespace my_books.Data.Services
{
    public interface IBooksService
    {
        void AddBookWithAuthors(BookVM book);
        List<Book> GetAllBooks();
        BookWithAuthorsVM GetBookById(int bookId);
        Book UpdateBookById(int bookId, BookVM book);
        void DeleteBookById(int bookId);
        List<Book> SearchBooksByTitle(string title);
        Book UpdateBookByTitle(string title, BookVM book);
        void DeleteBookByTitle(string title);
    }
}