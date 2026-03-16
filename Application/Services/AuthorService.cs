using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public class AuthorService : IAuthorService
    {
        private readonly IUnitOfWork _unitOfWork;
        public AuthorService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<IEnumerable<AuthorDto>> GetAllAuthorsAsync()
        {
            var authors = await _unitOfWork.Authors.GetAllAsync();
            return authors.Select(a => new AuthorDto
            {
                Id = a.Id,
                FullName = a.FullName,
                Bio = a.Bio
            }).ToList();
        }
        public async Task<AuthorDto?> GetAuthorByIdAsync(int id)
        {
            var author = await _unitOfWork.Authors.GetByIdAsync(id);
            if (author == null) return null;
            return new AuthorDto
            {
                Id = author.Id,
                FullName = author.FullName,
                Bio = author.Bio
            };
        }
        public async Task AddAuthorAsync(AuthorDto dto)
        {
            var author = new Author
            {
                FullName = dto.FullName,
                Bio = dto.Bio
            };
            await _unitOfWork.Authors.AddAsync(author);
            await _unitOfWork.SaveChangesAsync();
        }
        public async Task UpdateAuthorAsync(AuthorDto dto)
        {
            var author = await _unitOfWork.Authors.GetByIdAsync(dto.Id);
            if (author != null)
            {
                author.FullName = dto.FullName;
                author.Bio = dto.Bio;
                _unitOfWork.Authors.Update(author);
                await _unitOfWork.SaveChangesAsync();
            }
        }
        public async Task DeleteAuthorAsync(int id)
        {
            var author = await _unitOfWork.Authors.GetByIdAsync(id);
            if (author != null)
            {
                _unitOfWork.Authors.Delete(author);
                await _unitOfWork.SaveChangesAsync();
            }
        }
    }
}
