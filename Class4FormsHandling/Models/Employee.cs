namespace Class4FormsHandling.Models
{
    public class Employee
    {
        public int id { get; set; }

        public string name { get; set; }

        public string designation { get; set; }
        public int age { get; set; }

        public city city { get; set; }

    }
    public enum city
    {
        Karachi,Islamabad,Lahore,Quetta
    }
}
