namespace NetMyLibrary
{
    public class Employee
    {
        public string? Name { get; set; }
        public DateTime BirthDate { get; set; }

        public override string ToString()
        {
            return $"Name: {Name}, BirthDate: {BirthDate.ToShortDateString()}";
        }
    }
}
