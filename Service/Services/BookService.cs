using Repository.Repositories.Interfaces;
using Service.DTOs.Book;
using Service.Services.Interfaces;

namespace Service.Services
{
    public class BookService : IBookService
    {
        //private readonly IBookRepository<> _bookrepository;

        public Task CreateAsync(BookCreateDto model)
        {
            throw new NotImplementedException();
        }
    }
}
