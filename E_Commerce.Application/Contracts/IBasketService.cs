using E_Commerce.Application.Common;
using E_Commerce.Application.DTOs.Basket;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application.Contracts
{
    public interface IBasketService
    {
        // Get Basket => Take BasketId , Return BasketDto
        Task<Result<BasketDto>> GetBasketAsync(string basketId, CancellationToken ct = default);
        // CreateOrUpdate Basket => Basket , Return Basket Ater Creation Or Update
        Task<Result<BasketDto>> CreateOrUpdateBasketAsync(BasketDto basket , TimeSpan? timeToLive = default , CancellationToken ct = default);
        // Delete Basket => BasketId , Return Boolean
        Task<Result<bool>> DeleteBasketAsync(string basketId, CancellationToken ct = default);
    }
}
