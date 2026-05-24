using System.Linq.Expressions;

namespace RentalProperty.Application.Interfaces
{
    /// <summary>
    /// Generic repository interface providing common CRUD operations.
    /// Implements the Repository Pattern for data access abstraction.
    /// </summary>
    /// <typeparam name="T">The entity type</typeparam>
    public interface IRepository<T> where T : class
    {
        // Read operations
        /// <summary>
        /// Gets an entity by its primary key
        /// </summary>
        Task<T?> GetByIdAsync(int id);

        /// <summary>
        /// Gets all entities from the database
        /// </summary>
        Task<IEnumerable<T>> GetAllAsync();

        /// <summary>
        /// Finds entities based on a predicate (filter condition)
        /// </summary>
        Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);

        // Write operations
        /// <summary>
        /// Adds a new entity to the database
        /// </summary>
        Task AddAsync(T entity);

        /// <summary>
        /// Updates an existing entity
        /// </summary>
        Task UpdateAsync(T entity);

        /// <summary>
        /// Deletes an entity by its primary key
        /// </summary>
        Task DeleteAsync(int id);

        /// <summary>
        /// Checks if an entity exists based on a predicate
        /// </summary>
        Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate);

        /// <summary>
        /// Saves all changes made to the database in a single transaction
        /// </summary>
        Task SaveChangesAsync();
    }
}
