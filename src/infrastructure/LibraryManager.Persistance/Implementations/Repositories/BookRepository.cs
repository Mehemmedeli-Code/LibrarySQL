using LibraryManager.Application.Interfaces.Repositories;
using LibraryManager.Domain.Entities;
using LibraryManager.Domain.Enums;
using LibraryManager.Persistance.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManager.Persistance.Implementations.Repositories
{
    public class BookRepository : IBookRepository
    {
        private readonly AppDbContext _context;
        public BookRepository(AppDbContext context)
        {
            _context = context;
        }
        public void AddBook(Book book)
        {
          _context.Add(book);
          _context.SaveChanges();
        }
        public Book? GetBookById(int bookId)
        {
            return _context.Books.FirstOrDefault(b => b.Id == bookId);
        }

        public List<Book> GetAllBooks()
        {
            return _context.Books.Include(a => a.Author).ToList();
        }

        public void DeleteBook(Book book)
        {
            _context.Books.Remove(book);
            _context.SaveChanges();
        }

        public bool IsBookReserved(int id)
        {
            return _context.ReservedItems.Any(r => r.BookId == id && (r.Status == Status.Confirmed || r.Status == Status.Started));
        }




    }
}
