using LibraryManager.Application.Interfaces.Repositories;
using LibraryManager.Application.Interfaces.Services;
using LibraryManager.Application.Utilities;
using LibraryManager.Domain.Entities;
using LibraryManager.Persistance.Data;
using LibraryManager.Persistance.Implementations.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManager.Persistance.Implementations.Services
{
    public class BookService : IBookService
    {

        private readonly BookRepository _bookRepository;
        private readonly AuthorRepository _authorRepository;


        public BookService(BookRepository bookRepository, AuthorRepository authorRepository)
        {
            _bookRepository = bookRepository;
            _authorRepository = authorRepository;
            
        }

    


        // Create Book
        public void CreateBook()
        {
            Helper.ColorfulWriteLine("Enter Book Name:", ConsoleColor.Green);
            string name = Helper.GetStringInput();

            Helper.ColorfulWriteLine("Enter Page Count:", ConsoleColor.Green);
            int pageCount = Helper.GetIntInput();

            Helper.ColorfulWriteLine("Enter Author Id:", ConsoleColor.Green);
            int authorId = Helper.GetIntInput();

            // Author yoxlama

            Author? author = _authorRepository.GetAuthorById(authorId);

            if (author == null)
            {
                Helper.ColorfulWriteLine("Author not found. Cannot create book.", ConsoleColor.Red);
                return;
            }

            Book newBook = new Book
            {
                Name = name,
                PageCount = pageCount,
                AuthorId = authorId,
                Author = author
            };

            _bookRepository.AddBook(newBook);
            Helper.ColorfulWriteLine("Book created successfully!", ConsoleColor.Green);
        }



        public void DeleteBook()
        {
            Helper.ColorfulWriteLine("Enter Book Id to delete:", ConsoleColor.Green);
            int bookId = Helper.GetIntInput();

            Book? book = _bookRepository.GetBookById(bookId);
            if (book == null)
            {
                Helper.ColorfulWriteLine("Book not found. Cannot delete.", ConsoleColor.Red);
                return;
            }

            if (_bookRepository.IsBookReserved(bookId))
            {
                Helper.ColorfulWriteLine("This book is currently reserved (active) and cannot be deleted.", ConsoleColor.Red);
                return;
            }

            _bookRepository.DeleteBook(book);
            Helper.ColorfulWriteLine("Book deleted successfully!", ConsoleColor.Green);
        }


        public Book? GetBookById()
        {
            Helper.ColorfulWriteLine("Enter Book Id", ConsoleColor.Green);
            int bookId = Helper.GetIntInput();

            Book? book = _bookRepository.GetBookById(bookId);
            if (book == null)
            {
                Helper.ColorfulWriteLine("Book not found", ConsoleColor.Red);
            }
            return _bookRepository.GetBookById(bookId);
        }

        public void ShowBookById()
        {
            Book? book = GetBookById();
            if (book != null)
            {
                Helper.ColorfulWriteLine($"Book Id: {book.Id}, Name: {book.Name}, Page Count: {book.PageCount}, Author Id: {book.AuthorId}", ConsoleColor.Yellow);
            }
        }


        public void GetAllBooks()
        {
            List<Book> books = _bookRepository.GetAllBooks();

            foreach (var book in books)
            {
                Console.WriteLine($"Id: {book.Id}, Name: {book.Name}, Pages: {book.PageCount}, Author: {book.Author?.Name}");
            }
        }



        public void AssignAuthorToBook()
        {
            throw new NotImplementedException();
        }

        public void RemoveAuthorFromBook()
        {
            throw new NotImplementedException();
        }

        public void UpdateBook()
        {
            throw new NotImplementedException();
        }
    }
}