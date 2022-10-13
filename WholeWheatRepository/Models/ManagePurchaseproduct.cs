using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WholeWheatRepository.Models
{
    class ManagePurchaseproduct
    {
        public int PurchaseId { get; set; }
        public DateTime PurchaseDate { get; set; }
        public int ProductId { get; set; }
        public int SubproductId { get; set; }
        public int SupplierId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitCost { get; set; }
        public decimal Subtotal { get; set; }
        public string Attachmentimage { get; set; }
        public string Description { get; set; }
        public decimal Total { get; set; }
        public int CompanyId { get; set; }
      
    }
}
