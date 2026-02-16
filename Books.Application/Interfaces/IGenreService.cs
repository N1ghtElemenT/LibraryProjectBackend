using Books.Application.DTOs.GenreDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Books.Application.Interfaces
{
    public interface IGenreService
    {
        /// <summary>
        /// Повертає всі жанри
        /// </summary>
        /// <returns>Колекція GenreReadDto</returns>
        Task<ICollection<GenreReadDto>> GetAllAsync();

        /// <summary>
        /// Повертає жанр по Id
        /// </summary>
        /// <param name="id">Id жанру</param>
        /// <returns>GenreReadDto або null, якщо не знайдено</returns>
        Task<GenreReadDto?> GetByIdAsync(int id);

        /// <summary>
        /// Створює новий жанр
        /// </summary>
        /// <param name="dto">DTO для створення жанру</param>
        /// <returns>Кількість змінених рядків у БД</returns>
        Task<int> CreateAsync(GenreCreateDto dto);

        /// <summary>
        /// Оновлює існуючий жанр
        /// </summary>
        /// <param name="id">Id жанру</param>
        /// <param name="dto">DTO з новими даними</param>
        /// <returns>Кількість змінених рядків у БД</returns>
        Task<int> UpdateAsync(int id, GenreCreateDto dto);

        /// <summary>
        /// Видаляє жанр по Id
        /// </summary>
        /// <param name="id">Id жанру</param>
        /// <returns>Кількість змінених рядків у БД</returns>
        Task<int> DeleteAsync(int id);

        Task<ICollection<GenreReadDto>> SearchAsync(string? title);
    }
}
