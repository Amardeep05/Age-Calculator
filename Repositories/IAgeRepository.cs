using Age_Calculator.Models;
namespace Age_Calculator.Repositories
{
    public interface IAgeRepository
    {
        Task<AgeCalculator> CalculateAgeAsync(DateTime dob);
    }
}
