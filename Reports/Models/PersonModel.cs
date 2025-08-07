namespace Reports.Models
{
    public class PersonModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Gender { get; set; }
        public int Age { get; set; }
        public DateTime Birthday { get; set; }
        
    }
}
