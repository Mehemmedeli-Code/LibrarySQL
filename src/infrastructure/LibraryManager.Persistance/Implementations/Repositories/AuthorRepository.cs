
using LibraryManager.Application.Interfaces.Repositories;
using LibraryManager.Domain.Entities;
using LibraryManager.Persistance.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManager.Persistance.Implementations.Repositories
{
    public class AuthorRepository : IAuthorRepository
    {
        private readonly AppDbContext _context;
        public AuthorRepository(AppDbContext context)
        {
            _context = context;
        }

        public void AddAuthor(Author author)
        {
            _context.Add(author);
            _context.SaveChanges();
        }

        public Author? GetAuthorById(int authorId)
        {
            return _context.Authors.FirstOrDefault(a => a.Id == authorId);
        }

        public List<Author> GetAllAuthors()
        {
            return _context.Authors.Include(a => a.Books).ToList();
        }
        public Author? GetAuthorBooks(int id)
        {
            return _context.Authors.Include(a => a.Books).FirstOrDefault(a => a.Id == id);
        }





    }
}
