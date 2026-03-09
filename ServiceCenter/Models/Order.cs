using System;

namespace ServiceCenter.Models
{
    public class Order
    {
        public string Device { get; set; }
        public string Brand { get; set; }
        public string Owner { get; set; }
        public string Phone { get; set; }
        public decimal Price { get; set; }
        public DateTime AcceptDate { get; set; }
        public DateTime IssueDate { get; set; }
        public bool Completed { get; set; }

        public static Order FromString(string line)
        {
            var p = line.Split(';');

            return new Order
            {
                Device = p[0],
                Brand = p[1],
                Owner = p[2],
                Phone = p[3],
                Price = decimal.Parse(p[4]),
                AcceptDate = DateTime.Parse(p[5]),
                IssueDate = DateTime.Parse(p[6]),
                Completed = bool.Parse(p[7])
            };
        }

        public override string ToString()
        {
            return $"{Device};{Brand};{Owner};{Phone};{Price};{AcceptDate};{IssueDate};{Completed}";
        }
    }
}