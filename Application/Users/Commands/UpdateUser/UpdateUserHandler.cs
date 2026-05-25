using Application.Common.Interfaces;
using Application.Users.Commands.CreateUser;
using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Users.Commands.UpdateUser
{
    public class UpdateUserHandler
    {
        private readonly IUserRepository _repo;

        public UpdateUserHandler(IUserRepository repo)
        {
            _repo = repo;
        }

        public async Task<int> Handle(UpdateUserRequest request)
        {
            var user = await _repo.GetByIdAsync(request.Id);

            if (user == null)
                return 0;

            user.Name = request.Name;
            user.Email = request.Email;
            await _repo.UpdateAsync(user);
            return user.Id;
        }
    }
}
