using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class CustomerStatementViewModel : InventoryCustomerViewModel
    {
        public List<CustomerStatement> CustomerStatement { get; set; }
    }
    public class SupplierStatementViewModel : SupplierViewModel
    {
        public List<CustomerStatement> SupplierStatement { get; set; }
    }
}
