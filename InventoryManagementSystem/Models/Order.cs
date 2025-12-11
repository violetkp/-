using System;
using System.ComponentModel.DataAnnotations;
using InventoryManagementSystem.Core;

namespace InventoryManagementSystem.Models
{
    public class Order : ObservableObject
    {
        private int _id;
        [Key]
        public int Id { get => _id; set => SetProperty(ref _id, value); }

        private int _productId;
        public int ProductId { get => _productId; set => SetProperty(ref _productId, value); }

        private Product? _product;
        public Product? Product { get => _product; set => SetProperty(ref _product, value); }

        private int _quantity;
        public int Quantity { get => _quantity; set => SetProperty(ref _quantity, value); }

        private DateTime _orderDate = DateTime.Now;
        public DateTime OrderDate { get => _orderDate; set => SetProperty(ref _orderDate, value); }

        private DateTime? _shippedDate;
        public DateTime? ShippedDate { get => _shippedDate; set => SetProperty(ref _shippedDate, value); }

        private int? _externalId;
        public int? ExternalId { get => _externalId; set => SetProperty(ref _externalId, value); }

        private string _status = "Ожидает";
        public string Status { get => _status; set => SetProperty(ref _status, value); }
    }
}
