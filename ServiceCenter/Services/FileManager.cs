using System.IO;

namespace ServiceCenter.Services
{
    public static class FileManager
    {
        public static string UsersFile = "Data/users.txt";
        public static string OrdersFile = "Data/orders.txt";

        public static void Init()
        {
            if (!Directory.Exists("Data"))
                Directory.CreateDirectory("Data");

            if (!File.Exists(UsersFile))
                File.WriteAllText(UsersFile, "admin;admin;1");

            if (!File.Exists(OrdersFile))
                File.Create(OrdersFile).Close();
        }
    }
}