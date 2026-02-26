namespace SurveySystem.Domain.Aggregates;

public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}