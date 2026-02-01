namespace dapper.project.Entities
{
    public class User 
    {
        public string Name{ get; set; }
        public int Age { get; set; }
        public string Address { get; set; }
        public  string  City { get; set; }


        public string UserCity(string city)
        {
            string result = $"the name of the city is: {city}";
            return result;
        }
    }
}
