using Roommanagement.DTOs;
using Roommanagement.Interfaces;
using Roommanagement.Models;

namespace Roommanagement.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repo;

        public UserService(IUserRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<UserDto>> GetAllAsync()
        {
            var users = await _repo.GetAllAsync();
            return users.Select(x => new UserDto
            {
                UserId = x.UserId,
                Username = x.Username,
                Email = x.Email,
                Phone = x.Phone
            });
        }

        public async Task<UserDto?> GetByIdAsync(int id)
        {
            var user = await _repo.GetByIdAsync(id);
            if (user == null) return null;

            return new UserDto
            {
                UserId = user.UserId,
                Username = user.Username,
                Email = user.Email,
                Phone = user.Phone
            };
        }

        public async Task<UserDto> AddAsync(CreateUserDto dto)
        {
            var user = new User
            {
                Username = dto.Username,
                Email = dto.Email,
                Phone = dto.Phone
            };

            var created = await _repo.AddAsync(user);

            return new UserDto
            {
                UserId = created.UserId,
                Username = created.Username,
                Email = created.Email,
                Phone = created.Phone
            };
        }

        public async Task<UserDto?> UpdateAsync(int id, UpdateUserDto dto)
        {
            var user = await _repo.GetByIdAsync(id);
            if (user == null) return null;

            user.Username = dto.Username;
            user.Email = dto.Email;
            user.Phone = dto.Phone;

            var updated = await _repo.UpdateAsync(user);

            return new UserDto
            {
                UserId = updated.UserId,
                Username = updated.Username,
                Email = updated.Email,
                Phone = updated.Phone
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repo.DeleteAsync(id);
        }
    }
}
