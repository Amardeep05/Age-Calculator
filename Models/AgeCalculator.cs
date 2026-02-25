namespace Age_Calculator.Models
{
    public class AgeCalculator
    {
        public int Age { get; set; }
        public string ? Message { get; set; }
        public DateTime BirthDate { get; set; } = DateTime.MinValue;

    }
}
