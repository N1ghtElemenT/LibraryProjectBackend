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
    public class AuthorRepository : IAuthorRepository
    {
        private readonly LibraryDbContext _context;

        public AuthorRepository(LibraryDbContext context)
        {
            _context = context;
        }

        public async Task<int> CreateAsync(AuthorEntity entity)
        {
            await _context.Authors.AddAsync(entity);
            return await _context.SaveChangesAsync();
        }

        public async Task<int> DeleteAsync(int id)
        {
            var author = await _context.Authors.FindAsync(id);
            if (author == null) return 0;

            _context.Authors.Remove(author);
            return await _context.SaveChangesAsync();
        }

        public async Task<ICollection<AuthorEntity>> GetAllAsync()
        {
            return await _context.Authors.ToListAsync();
        }

        public async Task<AuthorEntity?> GetByIdAsync(int id)
        {
            return await _context.Authors.FindAsync(id);
        }

        public async Task<int> UpdateAsync(AuthorEntity entity)
        {
            _context.Authors.Update(entity);
            return await _context.SaveChangesAsync();
        }

        public async Task<ICollection<AuthorEntity>> SearchAsync(string? name)
        {
            var query = _context.Authors.AsQueryable();
            if (!string.IsNullOrWhiteSpace(name))
            {
                query = query.Where(a => a.Name.Contains(name) || a.Surname.Contains(name));
            }
            return await query.ToListAsync();
        }
    }
}
