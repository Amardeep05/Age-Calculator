using Age_Calculator.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Age_Calculator.Controllers
{
    public class AgeCalculatorController : Controller
    {
        private readonly IAgeRepository _ageRepository;
        public AgeCalculatorController(IAgeRepository ageRepository)
        {
            _ageRepository = ageRepository;
        }
        [HttpPost]
        public async Task<IActionResult> Index(DateTime dob)
        {
            var result = await _ageRepository.CalculateAgeAsync(dob);
            
            return View(result);
        }
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }
    }
}
