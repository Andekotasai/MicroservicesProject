using eCommerce.Core.DTO;
using eCommerce.Core.Entities;
using eCommerce.Core.IServiceContract;
using eCommerce.Core.RepositoryContract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eCommerce.Core.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository repo;

        public UserService(IUserRepository repo)
        {
            this.repo = repo;
        }



        public async Task<AuthenticationResponseDTO?> Login(LoginRequestDTO login)
        {

            ApplicationUser user = await repo.GetUserByEmailAndPassword(login.Email, login.Password);

            if (user is null)
            {
                return null;
            }
            return new AuthenticationResponseDTO
            {
                UserId = user.UserId,
                Email = user.Email,
                PersonName = user.PersonName,
                Token = "Token",
                Success = true
            };

        }

        public async Task<AuthenticationResponseDTO?> Register(RegisterRequestDTO registerRequest)
        {
            ApplicationUser user = await this.repo.AddUser(new ApplicationUser
            {
                Email = registerRequest.Email,
                Password = registerRequest.password,
                PersonName = registerRequest.PersonName,
                Gender = registerRequest.Gender.ToString()
            });

            if (user is null)
            {
                return null;
            }
            return new AuthenticationResponseDTO
            {
                UserId = user.UserId,
                Email = user.Email,
                PersonName = user.PersonName,
                Token = "Token",
                Success = true
            };
        }

    }
}
