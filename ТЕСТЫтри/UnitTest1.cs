using Moq;
using ТЕСТЫ_3;
using ТЕСТЫтри;

namespace ТЕСТЫтри
{
    public class Tests
    {

        [TestFixture]
        public class OrderProcessorTests
        {
            // Тест из методички: проверяем, что SendNotification вызывается при любых обстоятельствах (без проверки склада)
            [Test]
            public void ProcessOrder_WhenSuccessful_ShouldSendNotification()
            {
                var mockNotification = new Mock<INotificationService>();
                var mockStock = new Mock<IStockService>();
                mockStock.Setup(s => s.IsInStock(It.IsAny<int>())).Returns(true);

                var processor = new OrderProcessor(mockNotification.Object, mockStock.Object);

                processor.ProcessOrder(123, 456);

                mockNotification.Verify(n => n.SendNotification(It.IsAny<string>(), It.IsAny<string>()), Times.Once);
            }

            // ========== ДОМАШНЕЕ ЗАДАНИЕ ==========
            // Проверяем, что когда товар на складе есть (IsInStock = true),
            // то уведомление отправляется, и метод возвращает true.
            [Test]
            public void ProcessOrder_WhenProductIsInStock_ShouldSendNotificationAndReturnTrue()
            {
                var mockNotification = new Mock<INotificationService>();
                var mockStock = new Mock<IStockService>();

                mockStock.Setup(s => s.IsInStock(It.IsAny<int>())).Returns(true);

                var processor = new OrderProcessor(mockNotification.Object, mockStock.Object);

                bool result = processor.ProcessOrder(1, 100);

                Assert.IsTrue(result); 
                                       
                mockNotification.Verify(n => n.SendNotification(It.IsAny<string>(), It.IsAny<string>()), Times.Once);
            }

            // Дополнительный тест для ясности: когда товара нет, уведомление не отправляется
            [Test]
            public void ProcessOrder_WhenProductIsOutOfStock_ShouldNotSendNotificationAndReturnFalse()
            {
                var mockNotification = new Mock<INotificationService>();
                var mockStock = new Mock<IStockService>();
                mockStock.Setup(s => s.IsInStock(It.IsAny<int>())).Returns(false);

                var processor = new OrderProcessor(mockNotification.Object, mockStock.Object);

                bool result = processor.ProcessOrder(2, 200);

                Assert.IsFalse(result);
                // Проверяем, что SendNotification НЕ был вызван
                mockNotification.Verify(n => n.SendNotification(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
            }
        }
    }
}
