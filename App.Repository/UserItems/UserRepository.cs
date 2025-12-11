
using System;
using System.Collections.Generic;
using System.Text;

namespace App.Repository.UserItems
{
    public class UserRepository(AppDbContext context) : GenericRepository<User>(context), IUserRepository
    {
    }
}
