using OrderManagement.Application.Interfaces;
using OrderManagement.Domain.Entities;
using OrderManagement.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderManagement.Infraestructure.Persistence
{
    public class OrderRepository : IOrderRepository
    {
        private List<Order> _orders = new List<Order>();

        public async Task<Order> AddAsync(Order order, CancellationToken cancellationToken)
        {
            _orders.Add(order);
            return await Task.FromResult(order);
        }

        public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
        {
            _orders.RemoveAll(o => o.Id == id);
            return await Task.FromResult(true);
        }

        public async Task<List<Order>> GetAllAsync(int page, int pageSize, CancellationToken cancellationToken)
        {
            var skip = (page - 1) * pageSize;
            var orders = _orders.OrderBy(o => o.Description).Skip(skip).Take(pageSize).ToList();
            return await Task.FromResult(orders);
        }

        public async Task<Order?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            var order = _orders.FirstOrDefault(o => o.Id == id);
            return await Task.FromResult(order);
        }

        public async Task UpdateAsync(Order order, CancellationToken cancellationToken)
        {
            var existingOrder = _orders.FirstOrDefault(o => o.Id == order.Id);
            if (existingOrder != null)
            {
                _orders.Remove(existingOrder);
                _orders.Add(order);
            }
            await Task.CompletedTask;
        }

        public async Task<List<Order>> GetOrdersByStatusAsync(OrderStatus status, CancellationToken cancellationToken)
        {
            var orders = _orders.Where(o => o.Status == status).ToList();
            return await Task.FromResult(orders);
        }

        public async Task<int> GetTotalCountAsync(CancellationToken cancellationToken)
        {
            return await Task.FromResult(_orders.Count);
        }
    }
}
