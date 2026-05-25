using Application.Common.Interfaces;
using Application.Users.Commands.CreateUser;
using Application.Users.DTOs;
using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Users.Queries.GetUsers
{
    public class GetUsersHandler
    {
        private readonly IUserRepository _repo;

        public GetUsersHandler(IUserRepository repo)
        {
            _repo = repo;
        }
        public async Task<List<UserDto>> Handle(GetUsersRequest request)
        {
            var lstUsers =  await _repo.GetAllAsync();
            return lstUsers.Select(s=> new UserDto(s.Id, s.Name, s.Email ) ).ToList();
        }
    }
}
