using Moq;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using Test.TestHelpers;
using System.Threading.Tasks;
using System.Threading;
using System.Data.Entity.Infrastructure;

namespace Test.TestHelpers
{
    internal static class MockDbSetFactory
    {
        public static Mock<DbSet<T>> Create<T>(List<T> data) where T : class
        {
            var queryable = data.AsQueryable();

            var mockSet = new Mock<DbSet<T>>();
            mockSet.As<IDbAsyncEnumerable<T>>()
                   .Setup(m => m.GetAsyncEnumerator())
                   .Returns(new AsyncEnumerator<T>(queryable.GetEnumerator()));

            mockSet.As<IQueryable<T>>()
                   .Setup(m => m.Provider)
                   .Returns(new AsyncQueryProvider<T>(queryable.Provider));

            mockSet.As<IQueryable<T>>()
                   .Setup(m => m.Expression).Returns(queryable.Expression);
            mockSet.As<IQueryable<T>>()
                   .Setup(m => m.ElementType).Returns(queryable.ElementType);
            mockSet.As<IQueryable<T>>()
                   .Setup(m => m.GetEnumerator()).Returns(() => queryable.GetEnumerator());

            // Setup Add/Remove to operate on the underlying list when called in tests
            mockSet.Setup(d => d.Add(It.IsAny<T>())).Callback<T>(data.Add);
            mockSet.Setup(d => d.Remove(It.IsAny<T>())).Callback<T>(t => data.Remove(t));

            // Setup FindAsync by trying to find property named Id, ProductId, CategoryId or CustomerId
            mockSet.Setup(d => d.FindAsync(It.IsAny<object[]>())).Returns<object[]>(ids =>
            {
                var id = ids.FirstOrDefault();
                var item = data.FirstOrDefault(e =>
                {
                    var t = e.GetType();
                    var prop = t.GetProperty("Id") ?? t.GetProperty("ProductId") ?? t.GetProperty("CategoryId") ?? t.GetProperty("CustomerId");
                    if (prop == null) return false;
                    var val = prop.GetValue(e);
                    return val != null && val.Equals(id);
                });
                return Task.FromResult(item);
            });

            return mockSet;
        }
    }
}
