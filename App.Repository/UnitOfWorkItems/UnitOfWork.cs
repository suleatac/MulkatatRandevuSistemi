using System;
using System.Collections.Generic;
using System.Text;

namespace App.Repository.UnitOfWorkItems
{
    public class UnitOfWork(AppDbContext context):IUnitOfWork
    {
        public async Task<int> SaveChangesAsync()
        {
            return await context.SaveChangesAsync();
        }
    }
}
