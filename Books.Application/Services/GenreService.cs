using AutoMapper;
using Books.Application.DTOs.GenreDTOs;
using Books.Application.Interfaces;
using Books.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Books.Application.Services
{
    public class GenreService : IGenreService
    {
        private readonly IGenreRepository _repository;
        private readonly IMapper _mapper;

        public GenreService(IGenreRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<int> CreateAsync(GenreCreateDto dto)
        {
            var entity = _mapper.Map<GenreEntity>(dto);
            return await _repository.CreateAsync(entity);
        }

        public async Task<int> DeleteAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }

        public async Task<ICollection<GenreReadDto>> GetAllAsync()
        {
            var genres = await _repository.GetAllAsync();
            return _mapper.Map<ICollection<GenreReadDto>>(genres);
        }

        public async Task<GenreReadDto?> GetByIdAsync(int id)
        {
            var genre = await _repository.GetByIdAsync(id);
            return genre == null ? null : _mapper.Map<GenreReadDto>(genre);
        }

        public async Task<int> UpdateAsync(int id, GenreCreateDto dto)
        {
            var entity = _mapper.Map<GenreEntity>(dto);
            entity.Id = id;
            return await _repository.UpdateAsync(entity);
        }

        public async Task<ICollection<GenreReadDto>> SearchAsync(string? title)
        {
            var genres = await _repository.SearchAsync(title);
            return _mapper.Map<ICollection<GenreReadDto>>(genres);
        }
    }
}
