using Application.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Users.Commands.DeleteUser
{
    public class DeleteUserHandler
    {
        private readonly IUserRepository _userRepository;
        public DeleteUserHandler(IUserRepository userRepository) {
            _userRepository = userRepository;   
        }

        public async Task Handle(DeleteUserRequest request)
        {
            var user = await _userRepository.GetByIdAsync(request.Id);
            if (user == null)
                throw new Exception("User not found");
            await _userRepository.DeleteAsync(user);
        }
    }
}
