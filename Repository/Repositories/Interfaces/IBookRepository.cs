using Domain.Entities;

namespace Repository.Repositories.Interfaces
{
    public interface IBookRepository<Book> : IBaseRepository<Book> where Book : BaseEntity
    {

    }
}