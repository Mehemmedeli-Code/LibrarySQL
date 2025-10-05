using LibraryManager.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManager.Application.Interfaces.Services
{
    public interface IBookService
    {
        void CreateBook();
        void UpdateBook();
        void DeleteBook();
        Book GetBookById();
        void ShowBookById();
        void GetAllBooks();
        void AssignAuthorToBook();

    }
}
