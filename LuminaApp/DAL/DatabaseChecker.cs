//using System;
//using System.Collections.Generic;
//using System.Text;

//namespace LuminaApp.DAL
//{
//    internal class DatabaseChecker
//    {
//    }
//}

using LuminaApp.DAL;
using Microsoft.EntityFrameworkCore;

namespace LuminaApp.DAL
{
    public class DatabaseChecker
    {
        private readonly AppDbContext _context;

        public DatabaseChecker(AppDbContext context)
        {
            _context = context;
        }

        public async Task<bool> CheckConnectionAsync()
        {
            return await _context.Database.CanConnectAsync();
        }
    }
}
