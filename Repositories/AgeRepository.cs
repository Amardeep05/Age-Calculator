using Age_Calculator.Data;
using Age_Calculator.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace Age_Calculator.Repositories
{
    public class AgeRepository: IAgeRepository
    {
        private readonly AppDBContext _context;
        public AgeRepository(AppDBContext context)
        {
            _context = context;
        }
        public async Task<AgeCalculator> CalculateAgeAsync(DateTime dob)
        {
            var vDOB = new SqlParameter("@DateOfBirth", dob);
            var vAge = new SqlParameter("@Age", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };
            var vMessage = new SqlParameter("@Message", SqlDbType.NVarChar, 255)
            {
                Direction = ParameterDirection.Output
            };
            await _context.Database.ExecuteSqlRawAsync("EXEC udp_CalculateAge @DateOfBirth, @Age OUTPUT, @Message OUTPUT", 
                vDOB,
                vAge,
                vMessage);
            return new AgeCalculator
            {
                Age = (int)vAge.Value,
                Message = (string)vMessage.Value
            };
        }
    }
}
