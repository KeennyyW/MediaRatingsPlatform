using System;
using Mrp.Models;
using Superpower.Parsers;
namespace Mrp.Data;

public class UserRepositoryStub : IUserRepository
{

    private readonly List<User> _users = new()
    {
        new User{ Id = 1, Username = "testUser1", PasswordHash = "Password"},
        new User{ Id = 2, Username = "testUser2", PasswordHash = "Password"},
        new User{ Id = 3, Username = "testUser3", PasswordHash = "Password"}
    };
    public User? GetById(int id)
    {
        return _users[1];
    }

    public List<User>? GetAll()
    {
        return _users;
    }

    public User? GetByUsername(string username)
    {
        foreach (User user in _users)
        {
            if (username == user.Username)
            {
                return user;
            }
        }
        return null;
    }

    public void Add(User user)
    {
        int nextId = _users[_users.Count - 1].Id + 1; 

        User newUser = new User();
        newUser.Id = nextId;
        newUser.Username = user.Username;
        newUser.PasswordHash = user.PasswordHash;

        _users.Add(newUser);
    }

    public User? GetByToken(string token)
    {
        return _users[1];
    }




    public void UpdateToken(string token, int id)
    {
        return;
    }


}
