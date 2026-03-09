namespace ServiceCenter.Models
{
    public class User
    {
        public string Login { get; set; }
        public string Password { get; set; }
        public int Role { get; set; }

        public static User FromString(string line)
        {
            var parts = line.Split(';');

            return new User
            {
                Login = parts[0],
                Password = parts[1],
                Role = int.Parse(parts[2])
            };
        }
    }
}