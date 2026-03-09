using System.Collections.Generic;
using System.IO;
using System.Linq;
using ServiceCenter.Models;

namespace ServiceCenter.Services
{
    public static class UserService
    {
        public static List<User> Load()
        {
            var list=new List<User>();
            foreach(var l in File.ReadAllLines(FileManager.UsersFile))
            {
                var p=l.Split(';');
                if(p.Length<3) continue;
                list.Add(new User{Login=p[0],Password=p[1],Role=int.Parse(p[2])});
            }
            return list;
        }

        public static void Save(List<User> list)
        {
            var lines=list.Select(u=>$"{u.Login};{u.Password};{u.Role}");
            File.WriteAllLines(FileManager.UsersFile,lines);
        }

        public static User Login(string login,string pass)
        {
            return Load().FirstOrDefault(u=>u.Login==login && u.Password==pass);
        }
    }
}