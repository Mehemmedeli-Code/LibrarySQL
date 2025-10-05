using LibraryManager.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManager.Application.Interfaces.Repositories
{
    public interface IAuthorRepository
    {
        void AddAuthor(Author author);
        Author? GetAuthorById(int authorId);
    }
}
