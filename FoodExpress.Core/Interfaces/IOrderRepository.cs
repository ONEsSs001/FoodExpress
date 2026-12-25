using FoodExpress.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace FoodExpress.Core.Interfaces
{
    public interface IOrderRepository
    {
        List<Order> GetAll();
        void Add(Order order);
        void Update(Order order);
    }
}
