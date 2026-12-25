using FoodExpress.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace FoodExpress.Core.Interfaces
{
    public interface IPromocodeRepository
    {
        List<Promocode> GetAll();
    }
}
