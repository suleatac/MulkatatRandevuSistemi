using System;
using System.Collections.Generic;
using System.Text;

namespace App.Repository.UnitOfWorkItems
{
    public interface IUnitOfWork
    {
        Task<int> SaveChangesAsync();
    }
}
