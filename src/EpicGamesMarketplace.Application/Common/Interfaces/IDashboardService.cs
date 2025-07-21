using EpicGamesMarketplace.Application.Common.Models;

namespace EpicGamesMarketplace.Application.Common.Interfaces;

public interface IDashboardService
{
    Task<SellerDashboardDto> GetSellerDashboardAsync(Guid userId);
    Task<BuyerDashboardDto> GetBuyerDashboardAsync(Guid userId);
    Task<AdminDashboardDto> GetAdminDashboardAsync();
}