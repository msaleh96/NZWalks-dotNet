using NZWalks.API.Models.Domain;
public enum SortOrder
{
    Asc,
    Desc
}


namespace NZWalks.API.Repositories
{
    public interface IWalkRepositories
    {
        Task<List<Walk>> GetAllAsync(string? name = null, SortOrder? sortBy = null, int page = 1, int pageSize = 10);

        Task<Walk?> GetByIdAsync(Guid id);

        Task<Walk> CreateAsync(Walk walk);

        Task<Walk?> UpdateAsync(Guid id, Walk walk);

        Task<Walk?> DeleteAsync(Guid id);
    }
}
