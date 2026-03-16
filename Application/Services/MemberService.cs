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
    public class MemberService : IMemberService
    {
        private readonly IUnitOfWork _unitOfWork;
        public MemberService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<IEnumerable<MemberDto>> GetAllMembersAsync()
        {
            var members = await _unitOfWork.Members.GetAllAsync();
            return members.Select(m => new MemberDto
            {
                Id = m.Id,
                FullName = m.FullName,
                Email = m.Email,
                PhoneNumber = m.PhoneNumber
            }).ToList();
        }
        public async Task<MemberDto?> GetMemberByIdAsync(int id)
        {
            var m = await _unitOfWork.Members.GetByIdAsync(id);
            if (m == null) return null;
            return new MemberDto { Id = m.Id, FullName = m.FullName, Email = m.Email, PhoneNumber = m.PhoneNumber };
        }
        public async Task AddMemberAsync(MemberDto dto)
        {
            var member = new Member
            {
                FullName = dto.FullName,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber
            };
            await _unitOfWork.Members.AddAsync(member);
            await _unitOfWork.SaveChangesAsync();
        }
        public async Task UpdateMemberAsync(MemberDto dto)
        {
            var member = await _unitOfWork.Members.GetByIdAsync(dto.Id);
            if (member != null)
            {
                member.FullName = dto.FullName;
                member.Email = dto.Email;
                member.PhoneNumber = dto.PhoneNumber;
                _unitOfWork.Members.Update(member);
                await _unitOfWork.SaveChangesAsync();
            }
        }
        public async Task DeleteMemberAsync(int id)
        {
            var member = await _unitOfWork.Members.GetByIdAsync(id);
            if (member != null)
            {
                _unitOfWork.Members.Delete(member);
                await _unitOfWork.SaveChangesAsync();
            }
        }
    }
}
