using FoodExpress.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace FoodExpress.Core.Interfaces
{
    public interface ICartRepository
    {
        Cart GetCart(int userId);
        void Save(Cart cart);
    }
}
