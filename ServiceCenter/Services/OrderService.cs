using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ServiceCenter.Models;

namespace ServiceCenter.Services
{
    public static class OrderService
    {
        public static List<Order> GetOrders()
        {
            return File.ReadAllLines(FileManager.OrdersFile)
                .Where(x => x.Length > 5)
                .Select(Order.FromString)
                .ToList();
        }

        public static void SaveOrders(List<Order> orders)
        {
            File.WriteAllLines(FileManager.OrdersFile,
                orders.Select(o => o.ToString()));
        }

        public static List<Order> GetPending()
        {
            return GetOrders()
                .Where(x => !x.Completed)
                .OrderBy(x => x.IssueDate)
                .ToList();
        }

        public static decimal GetIncome(DateTime start, DateTime end)
        {
            return GetOrders()
                .Where(x => x.Completed)
                .Where(x => x.IssueDate >= start && x.IssueDate <= end)
                .Sum(x => x.Price);
        }

        public static List<Order> SearchOwner(string owner)
        {
            return GetOrders()
                .Where(x => x.Owner.ToLower().Contains(owner.ToLower()))
                .ToList();
        }
    }
}