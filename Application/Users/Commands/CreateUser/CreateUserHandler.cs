using Application.Common.Interfaces;
using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Users.Commands.CreateUser
{
    public class CreateUserHandler
    {
        private readonly IUserRepository _repo;

        public CreateUserHandler(IUserRepository repo)
        {
            _repo = repo;
        }
        public async Task<int> Handle(CreateUserRequest request)
        {
            var user = new User(request.Name, request.Email);

            await _repo.AddAsync(user);

            return user.Id;
        }
    }
}
