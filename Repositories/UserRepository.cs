using Microsoft.EntityFrameworkCore;
using Roommanagement.Interfaces;
using Roommanagement.Models;
using YourProject.Data;

namespace Roommanagement.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;

        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<User>> GetAllAsync()
        {
            return await _context.Tbl_Users.ToListAsync();
        }

        public async Task<User?> GetByIdAsync(int id)
        {
            return await _context.Tbl_Users.FirstOrDefaultAsync(x => x.UserId == id);
        }

        public async Task<User> AddAsync(User user)
        {
            _context.Tbl_Users.Add(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<User> UpdateAsync(User user)
        {
            _context.Tbl_Users.Update(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var user = await _context.Tbl_Users.FindAsync(id);
            if (user == null) return false;

            _context.Tbl_Users.Remove(user);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
