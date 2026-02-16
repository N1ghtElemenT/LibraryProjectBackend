using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Books.Domain.Entities;

namespace Books.Application.Interfaces
{
    public interface IAuthorRepository
    {
        Task<ICollection<AuthorEntity>> GetAllAsync();
        Task<AuthorEntity?> GetByIdAsync(int id);
        Task<int> CreateAsync(AuthorEntity entity);
        Task<int> UpdateAsync(AuthorEntity entity);
        Task<int> DeleteAsync(int id);
        Task<ICollection<AuthorEntity>> SearchAsync(string? name);
    }
}
