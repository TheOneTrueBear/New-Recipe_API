using New_Recipe_API.DbContexts;
using New_Recipe_API.Models;
using New_Recipe_API.Repositories;
using New_Recipe_API.Repositories.Interfaces;
using New_Recipe_API.Service.Interfaces;

namespace New_Recipe_API.Service
{
    public class AuthService : IAuthService
    {
        private APIDbContext _context;
        private IUserRepository _userRepo;

        public AuthService(APIDbContext context, IUserRepository userRepo)
        {
            _context = context;
            _userRepo = userRepo;
        }

        //Add password hashing 
        public async Task<User?> AuthenticateUser(string username, string password)
        {
            List<User> users = _userRepo.GetAll().ToList();

            User? user = users.FirstOrDefault(u => u.UserName == username);

            if (user == null)
            {
                return null;
            }
            return user;

        }
    }
}
