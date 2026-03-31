using System;
using System.Collections.Generic;
using System.Linq;
using Recipes_Core.Data; // Replace with your actual DbContext namespace
using Recipes_Core.Models; // Replace with your LoginAttempt model namespace
using Recipes_Core.Repositories.Interfaces;
using Recipes_Core.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace Recipes_Core.Repositories
{
    public class LoginAttemptRepository : ILoginAttemptRepository
    {
        private readonly AppDbContext _context;

        public LoginAttemptRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<LoginAttempt>> GetAttemptsByUsernameAsync(string username, DateTime since)
        {
            return await _context.LoginAttempts
                                 .Where(a => a.UserName == username && a.Timestamp >= since)
                                 .OrderByDescending(a => a.Timestamp)
                                 .ToListAsync();
        }

        public async Task<IEnumerable<LoginAttempt>> GetAttemptsByIpAsync(string ipAddress, DateTime since)
        {
            return await _context.LoginAttempts
                                 .Where(a => a.IPAddress == ipAddress && a.Timestamp >= since)
                                 .OrderByDescending(a => a.Timestamp)
                                 .ToListAsync();
        }
    }
}

