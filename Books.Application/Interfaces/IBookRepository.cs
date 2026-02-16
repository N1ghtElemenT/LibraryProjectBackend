using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Books.Application.DTOs.BookDTOs;
using Books.Domain;
using Books.Domain.Entities;

namespace Books.Application.Interfaces
{
    public interface IBookRepository
    {
        Task<ICollection<BookEntity>> GetAllBooksAsync();
        Task<BookEntity?> GetBookByIdAsync(int id);
        Task<int?> AddBookAsync(BookEntity book, ICollection<int>? authorIds);
        Task<ICollection<BookEntity>> GetPagedAsync(int pageNum, int limit);
        Task<ICollection<BookEntity>> SearchAsync(string? title, string? authorName, int? year, int? genreId);
    }
}
