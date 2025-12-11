using System;
using System.Collections.Generic;
using System.Text;

namespace App.Repository
{
    public interface IGenericRepository<T> where T : class
    {
        IQueryable<T> GetAll();
        ValueTask<T?> GetByIdAsync(int Id);
        ValueTask AddAsync(T entity);
        void Delete(T entity);
        void Update(T entity);
    }
}
