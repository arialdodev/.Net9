
namespace PruebaTecnica3.Domain.SeedWork
{
    public interface IRepository<T> where T : class
    {
        Task<bool> Create(T Entity);
        Task<List<T>> GetAll(int? resourceTypeId);
    }
}
