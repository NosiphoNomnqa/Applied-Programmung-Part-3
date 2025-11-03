using Microsoft.EntityFrameworkCore;
using Moq;
using AAPRPOEPART2.Models;
using System.Linq.Expressions;

namespace AAPRPOEPART2.Tests.Helpers
{
    public static class DbContextTestHelper
    {
        public static Mock<DbSet<T>> CreateMockDbSet<T>(IQueryable<T> data) where T : class
        {
            var mockSet = new Mock<DbSet<T>>();
            mockSet.As<IQueryable<T>>().Setup(m => m.Provider).Returns(data.Provider);
            mockSet.As<IQueryable<T>>().Setup(m => m.Expression).Returns(data.Expression);
            mockSet.As<IQueryable<T>>().Setup(m => m.ElementType).Returns(data.ElementType);
            mockSet.As<IQueryable<T>>().Setup(m => m.GetEnumerator()).Returns(data.GetEnumerator());
            return mockSet;
        }

        public static Mock<FoundationDbContext> CreateMockDbContext()
        {
            return new Mock<FoundationDbContext>(new DbContextOptions<FoundationDbContext>());
        }
    }
}