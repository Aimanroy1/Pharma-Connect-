using Project.Data;
using Project.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace Project.Services
{
    public class AdminService
    {
        private readonly CandidateContext _context;

        public AdminService(CandidateContext context)
        {
            _context = context;
        }

        public async Task<AdminLogin> AuthenticateAdminAsync(string email, string password)
        {
            var admin = await _context.AdminLogins
                .FirstOrDefaultAsync(a => a.Email == email);

            if (admin == null)
                return null;

            // Hash the provided password and compare with stored hash
            var hashedPassword = HashPassword(password);
            if (admin.Password != hashedPassword)
                return null;

            return admin;
        }

        public async Task<bool> CreateAdminAsync(AdminLogin admin)
        {
            try
            {
                admin.Password = HashPassword(admin.Password);
                admin.CreatedAt = DateTime.Now;
                admin.UpdatedAt = DateTime.Now;

                _context.AdminLogins.Add(admin);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<List<AdminLogin>> GetAllAdminsAsync()
        {
            return await _context.AdminLogins.ToListAsync();
        }

        public async Task<AdminLogin> GetAdminByIdAsync(int id)
        {
            return await _context.AdminLogins.FindAsync(id);
        }

        public async Task<bool> UpdateAdminAsync(AdminLogin admin)
        {
            try
            {
                var existingAdmin = await _context.AdminLogins.FindAsync(admin.Id);
                if (existingAdmin == null)
                    return false;

                existingAdmin.Name = admin.Name;
                existingAdmin.Email = admin.Email;
                existingAdmin.Phone = admin.Phone;
                existingAdmin.Address = admin.Address;
                existingAdmin.Role = admin.Role;
                existingAdmin.UpdatedAt = DateTime.Now;

                // Only update password if provided
                if (!string.IsNullOrEmpty(admin.Password))
                {
                    existingAdmin.Password = HashPassword(admin.Password);
                }

                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<bool> DeleteAdminAsync(int id)
        {
            try
            {
                var admin = await _context.AdminLogins.FindAsync(id);
                if (admin == null)
                    return false;

                _context.AdminLogins.Remove(admin);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<bool> AdminExistsAsync(string email)
        {
            return await _context.AdminLogins.AnyAsync(a => a.Email == email);
        }

        private string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(hashedBytes);
            }
        }
    }
}
