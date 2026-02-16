using AutoMapper;
using Books.Application.DTOs.AuthorDTOs;
using Books.Application.Interfaces;
using Books.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Books.Application.Services
{
    public class AuthorService : IAuthorService
    {
        private readonly IAuthorRepository _repository;
        private readonly IMapper _mapper;

        public AuthorService(IAuthorRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<int> CreateAsync(AuthorCreateDto dto)
        {
            var entity = _mapper.Map<AuthorEntity>(dto);
            return await _repository.CreateAsync(entity);
        }

        public async Task<int> DeleteAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }

        public async Task<ICollection<AuthorReadDto>> GetAllAsync()
        {
            var authors = await _repository.GetAllAsync();
            return _mapper.Map<ICollection<AuthorReadDto>>(authors);
        }

        public async Task<AuthorReadDto?> GetByIdAsync(int id)
        {
            var author = await _repository.GetByIdAsync(id);
            return author == null ? null : _mapper.Map<AuthorReadDto>(author);
        }

        public async Task<int> UpdateAsync(int id, AuthorCreateDto dto)
        {
            var entity = _mapper.Map<AuthorEntity>(dto);
            entity.Id = id;
            return await _repository.UpdateAsync(entity);
        }

        public async Task<ICollection<AuthorReadDto>> SearchAsync(string? name)
        {
            var authors = await _repository.SearchAsync(name);
            return _mapper.Map<ICollection<AuthorReadDto>>(authors);
        }
    }
}
