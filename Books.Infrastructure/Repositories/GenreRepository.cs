using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Books.Application.Interfaces;
using Books.Domain.Entities;
using Books.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Books.Infrastructure.Repositories
{
    public class GenreRepository : IGenreRepository
    {
        private readonly LibraryDbContext _context;

        public GenreRepository(LibraryDbContext context)
        {
            _context = context;
        }

        public async Task<int> CreateAsync(GenreEntity entity)
        {
            await _context.Genres.AddAsync(entity);
            return await _context.SaveChangesAsync();
        }

        public async Task<int> DeleteAsync(int id)
        {
            var genre = await _context.Genres.FindAsync(id);
            if (genre == null) return 0;

            _context.Genres.Remove(genre);
            return await _context.SaveChangesAsync();
        }

        public async Task<ICollection<GenreEntity>> GetAllAsync()
        {
            return await _context.Genres.ToListAsync();
        }

        public async Task<GenreEntity?> GetByIdAsync(int id)
        {
            return await _context.Genres.FindAsync(id);
        }

        public async Task<int> UpdateAsync(GenreEntity entity)
        {
            _context.Genres.Update(entity);
            return await _context.SaveChangesAsync();
        }

        public async Task<ICollection<GenreEntity>> SearchAsync(string? title)
        {
            var query = _context.Genres.AsQueryable();
            if (!string.IsNullOrWhiteSpace(title))
            {
                query = query.Where(g => g.Title.Contains(title));
            }
            return await query.ToListAsync();
        }
    }
}
