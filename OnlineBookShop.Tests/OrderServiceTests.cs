using Microsoft.EntityFrameworkCore;
using OnlineBookShop.Models;
using OnlineBookShop.Services;
using Xunit;

namespace OnlineBookShop.Tests
{
    public class OrderServiceTests
    {
        [Fact]
        public async Task CreateOrderAsync_WithEnoughStock_CreatesOrderReducesStockAndCalculatesTotal()
        {
            using var context = TestHelpers.CreateContext();
            var book = await TestHelpers.SeedBookAsync(context, stock: 10, price: 15m);
            var service = new OrderService(context);

            var items = new List<OrderItem> { new() { BookId = book.BookId, Quantity = 3, UnitPrice = 15m } };
            var result = await service.CreateOrderAsync("Ivan", "Petrov", "ivan@test.com", "0888123456", items);

            Assert.True(result);
            var order = await context.Orders.SingleAsync();
            Assert.Equal("Pending", order.OrderStatus);
            Assert.Equal(45m, order.TotalAmount);
            Assert.Equal(7, (await context.Books.FindAsync(book.BookId))!.StockQuantity);
        }

        [Fact]
        public async Task CreateOrderAsync_WithInsufficientStock_ReturnsFalseAndDoesNotChangeStock()
        {
            using var context = TestHelpers.CreateContext();
            var book = await TestHelpers.SeedBookAsync(context, stock: 2);
            var service = new OrderService(context);

            var items = new List<OrderItem> { new() { BookId = book.BookId, Quantity = 5, UnitPrice = 20m } };
            var result = await service.CreateOrderAsync("Ivan", "Petrov", "ivan@test.com", "0888123456", items);

            Assert.False(result);
            Assert.Empty(await context.Orders.ToListAsync());
            Assert.Equal(2, (await context.Books.FindAsync(book.BookId))!.StockQuantity);
        }

        [Fact]
        public async Task CreateOrderAsync_WithNonExistingBook_ReturnsFalse()
        {
            using var context = TestHelpers.CreateContext();
            var service = new OrderService(context);

            var items = new List<OrderItem> { new() { BookId = 999, Quantity = 1, UnitPrice = 10m } };
            var result = await service.CreateOrderAsync("Ivan", "Petrov", "ivan@test.com", "0888123456", items);

            Assert.False(result);
            Assert.Empty(await context.Orders.ToListAsync());
        }

        [Fact]
        public async Task CreateOrderAsync_WithExistingCustomerEmail_ReusesCustomer()
        {
            using var context = TestHelpers.CreateContext();
            var book = await TestHelpers.SeedBookAsync(context);
            var customer = await TestHelpers.SeedCustomerAsync(context, "same@test.com");
            var service = new OrderService(context);

            var items = new List<OrderItem> { new() { BookId = book.BookId, Quantity = 1, UnitPrice = 20m } };
            await service.CreateOrderAsync("Other", "Name", "same@test.com", "0888000000", items);

            Assert.Single(await context.Customers.ToListAsync());
            Assert.Equal(customer.CustomerId, (await context.Orders.SingleAsync()).CustomerId);
        }

        [Fact]
        public async Task ApproveOrderAsync_ExistingOrder_SetsStatusToApproved()
        {
            using var context = TestHelpers.CreateContext();
            var customer = await TestHelpers.SeedCustomerAsync(context);
            var order = new Order { CustomerId = customer.CustomerId, OrderStatus = "Pending", TotalAmount = 10m };
            context.Orders.Add(order);
            await context.SaveChangesAsync();
            var service = new OrderService(context);

            var result = await service.ApproveOrderAsync(order.OrderId);

            Assert.True(result);
            Assert.Equal("Approved", (await context.Orders.FindAsync(order.OrderId))!.OrderStatus);
        }

        [Fact]
        public async Task ApproveOrderAsync_NonExistingOrder_ReturnsFalse()
        {
            using var context = TestHelpers.CreateContext();
            var service = new OrderService(context);

            var result = await service.ApproveOrderAsync(12345);

            Assert.False(result);
        }

        [Fact]
        public async Task RejectOrderAsync_RestoresStockAndCannotRejectTwice()
        {
            using var context = TestHelpers.CreateContext();
            var book = await TestHelpers.SeedBookAsync(context, stock: 5);
            var service = new OrderService(context);
            var items = new List<OrderItem> { new() { BookId = book.BookId, Quantity = 2, UnitPrice = 20m } };
            await service.CreateOrderAsync("Ivan", "Petrov", "ivan@test.com", "0888123456", items);
            var orderId = (await context.Orders.SingleAsync()).OrderId;

            var firstReject = await service.RejectOrderAsync(orderId);
            var secondReject = await service.RejectOrderAsync(orderId);

            Assert.True(firstReject);
            Assert.False(secondReject);
            Assert.Equal("Rejected", (await context.Orders.FindAsync(orderId))!.OrderStatus);
            Assert.Equal(5, (await context.Books.FindAsync(book.BookId))!.StockQuantity);
        }
    }
}
