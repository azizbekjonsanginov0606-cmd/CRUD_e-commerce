namespace Infrastructure.Interfaces;

public interface IAnalyticsService
{
    void GetTop5Products();
    void GetTotalRevenue();
    void GetTopUsers();
    void GetTopCategories();
    void GetLowStockProducts();
}