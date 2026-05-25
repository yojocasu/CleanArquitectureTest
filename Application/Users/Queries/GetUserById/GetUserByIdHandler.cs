using Application.Common.Interfaces;
using Application.Users.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Users.Queries.GetUserById
{
    public class GetUserByIdHandler
    {
        private readonly IUserRepository _userRepository;

        public GetUserByIdHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<UserDto?> Handle(GetUserByIdRequest request)
        {
            var user = await _userRepository.GetByIdAsync(request.Id);
            if (user == null)
                return null;
            
            return new UserDto(user.Id,user.Name,user.Email);
        }
    }
}
