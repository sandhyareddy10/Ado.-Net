using ADO.NetParameterizedLib;

Categories Obj = new Categories();
Obj.GetCategoriessById(1);

Customers Pro = new Customers();
Pro.GetCustomersById(4);

Employes Emp = new Employes();
Emp.GetEmployesById(5);

Order Ord = new Order();
Ord.GetOrderById(10248);


OrderDetails Order = new OrderDetails();
Order.GetOrderDetailsById(2);

Products obj = new Products();
obj.GetProductsById(2);

Shippers ShipperObj = new Shippers();
ShipperObj.GetShippersById(3);

Suppliers Suppliersobj = new Suppliers();
Suppliersobj.GetSupplierById(3);