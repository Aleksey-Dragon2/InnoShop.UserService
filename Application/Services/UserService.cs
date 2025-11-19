using Application.Abstractions;
using Domain.Models;
namespace Application.Services
{
    public class UserService : IUserService
    {
        public Task<IEnumerable<User>> GetAllAsync()
        {

        }
    }
}
