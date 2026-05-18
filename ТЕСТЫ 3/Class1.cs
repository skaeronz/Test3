using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ТЕСТЫ_3
{
    public interface INotificationService
    {
        void SendNotification(string recipient, string message);
    }

    public interface IStockService
    {
        bool IsInStock(int productId);
    }

    public class OrderProcessor
    {
        private readonly INotificationService _notificationService;
        private readonly IStockService _stockService;

        public OrderProcessor(INotificationService notificationService, IStockService stockService)
        {
            _notificationService = notificationService;
            _stockService = stockService;
        }

        public bool ProcessOrder(int orderId, int productId)
        {
            if (!_stockService.IsInStock(productId))
            {
                Console.WriteLine($"Товара #{productId} нет на складе.");
                return false;
            }

            Console.WriteLine($"Заказ #{orderId} успешно обработан.");
            _notificationService.SendNotification("customer@email.com", $"Ваш заказ #{orderId} обработан.");
            return true;
        }
    }

}
