using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Books.Domain.Entities;

namespace Books.Application.Interfaces
{
    public interface IGenreRepository
    {
        Task<ICollection<GenreEntity>> GetAllAsync();
        Task<GenreEntity?> GetByIdAsync(int id);
        Task<int> CreateAsync(GenreEntity entity);
        Task<int> UpdateAsync(GenreEntity entity);
        Task<int> DeleteAsync(int id);
        Task<ICollection<GenreEntity>> SearchAsync(string? title);
    }
}
