using LibraryManager.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManager.Application.Interfaces.Services
{
    public interface IAuthorService
    {
        void CreateAuthor();
        void UpdateAuthor();
        void DeleteAuthor();
        Author GetAuthorById();
        void GetAllAuthors();

        void ShowAuthorBooks();
    }
}
