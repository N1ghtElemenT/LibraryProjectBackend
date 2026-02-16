using Books.Application.DTOs.BookDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Books.Application.Interfaces
{
    public interface IBookService
    {
        /// <summary>
        /// Створює нову книгу разом з авторами і жанром
        /// </summary>
        /// <param name="dto">DTO для створення книги</param>
        /// <returns>Id створеної книги</returns>
        Task<int?> CreateBookAsync(BookCreateDto dto);
        
        /// <summary>
        /// Повертає книгу по Id
        /// </summary>
        /// <param name="id">Id книги</param>
        /// <returns>BookReadDto або null, якщо не знайдено</returns>
        Task<BookReadDto?> GetBookByIdAsync(int id);

        /// <summary>
        /// Повертає всі книги
        /// </summary>
        /// <returns>Колекція BookReadDto</returns>
        Task<ICollection<BookReadDto>> GetAllBooksAsync();

        /// <summary>
        /// Повертає книги порціонно (пагінація)
        /// </summary>
        /// <param name="pageNum">Номер сторінки</param>
        /// <param name="limit">Кількість книг на сторінку</param>
        /// <returns>Колекція BookReadDto</returns>
        Task<ICollection<BookReadDto>> GetPagedAsync(int pageNum, int limit);

        Task<ICollection<BookReadDto>> SearchAsync(string? title, string? authorName, int? year, int? genreId);
    }
}
