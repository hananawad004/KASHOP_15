using KASHOP.DAL.Data;
using KASHOP.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace KASHOP.DAL.Repositories
{
    internal class UnitofWork : IUnitofWork

    {
        private readonly ApplicationDbContext _Context;
        private IGenericRepository<Category> _Categories;

        private IGenericRepository<Product> _Products;
        private IGenericRepository<RefreshToken> _RefreshTokens;

        public UnitofWork(ApplicationDbContext context)
        {
            _Context = context;
           
        }
        public IGenericRepository<Category> Categories
        {
            get
            {
                if (_Categories == null)
                {
                    _Categories = new GenericRepository<Category>(_Context);
                }
                return _Categories;
            }
        }
        public IGenericRepository<Product> Products
        {
            get
            {
                if (_Products == null)
                {
                    _Products = new GenericRepository<Product>(_Context);
                }
                return _Products;
            }
        }

        public IGenericRepository<RefreshToken> RefreshTokens
        {
            get
            {
                if (_RefreshTokens == null)
                {
                    _RefreshTokens = new GenericRepository<RefreshToken>(_Context);
                }
                return _RefreshTokens;
            }
        }

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await _Context.SaveChangesAsync(cancellationToken);
        }
    }
}
