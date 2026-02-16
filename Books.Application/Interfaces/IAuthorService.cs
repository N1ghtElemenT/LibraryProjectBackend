using Books.Application.DTOs.AuthorDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Books.Application.Interfaces
{
    public interface IAuthorService
    {
        /// <summary>
        /// Повертає всіх авторів
        /// </summary>
        /// <returns>Колекція AuthorReadDto</returns>
        Task<ICollection<AuthorReadDto>> GetAllAsync();

        /// <summary>
        /// Повертає автора по Id
        /// </summary>
        /// <param name="id">Id автора</param>
        /// <returns>AuthorReadDto або null, якщо не знайдено</returns>
        Task<AuthorReadDto?> GetByIdAsync(int id);

        /// <summary>
        /// Створює нового автора
        /// </summary>
        /// <param name="dto">DTO для створення автора</param>
        /// <returns>Кількість змінених рядків у БД</returns>
        Task<int> CreateAsync(AuthorCreateDto dto);

        /// <summary>
        /// Оновлює існуючого автора
        /// </summary>
        /// <param name="id">Id автора</param>
        /// <param name="dto">DTO з новими даними</param>
        /// <returns>Кількість змінених рядків у БД</returns>
        Task<int> UpdateAsync(int id, AuthorCreateDto dto);

        /// <summary>
        /// Видаляє автора по Id
        /// </summary>
        /// <param name="id">Id автора</param>
        /// <returns>Кількість змінених рядків у БД</returns>
        Task<int> DeleteAsync(int id);

        Task<ICollection<AuthorReadDto>> SearchAsync(string? name);
    }
}
