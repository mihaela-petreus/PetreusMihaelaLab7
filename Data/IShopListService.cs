using PetreusMihaelaLab7.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace PetreusMihaelaLab7.Data
{
    public interface IShopListService
    {
        Task<List<ShopList>> GetShopListsAsync();
        Task SaveShopListAsync(ShopList slist);
        Task DeleteShopListAsync(ShopList slist);
        Task<List<ShopList>> SearchShopListsAsync(string text);

    }
}
