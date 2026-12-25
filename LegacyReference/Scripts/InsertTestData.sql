
PRAGMA foreign_keys = ON;


INSERT INTO Suppliers
(SupplierID, Name, Address, ContactPerson, Phone, Email)
VALUES
(1, 'Kvarn AB', 'Kvarngatan 10, Göteborg', 'Anna Svensson', '031123456', 'anna@kvarn.se'),
(2, 'Bagerigrossisten AB', 'Industrivägen 5, Göteborg', 'Erik Larsson', '031654321', 'erik@bagerigrossisten.se');


INSERT INTO Ingredients (IngredientID, Name)
VALUES
(1, 'Vetemjöl'),
(2, 'Socker'),
(3, 'Smör'),
(4, 'Kanel'),
(5, 'Jäst');


INSERT INTO SupplierIngredients
(SupplierIngredientID, SupplierID, IngredientID, ArticleNumber, PricePerKg)
VALUES
(1, 1, 1, 'MJ001', 12.50),
(2, 1, 2, 'SO001', 15.00),
(3, 2, 3, 'SM001', 85.00),
(4, 2, 4, 'KA001', 120.00),
(5, 2, 5, 'JA001', 45.00),
(6, 2, 1, 'MJ002', 13.50);

INSERT INTO Products (ProductID, Name)
VALUES
(1, 'Kanelbullar'),
(2, 'Vetebröd');


INSERT INTO Recipes (ProductID, IngredientID, QuantityKg)
VALUES
(1, 1, 0.5),
(1, 2, 0.1),
(1, 3, 0.1),
(1, 4, 0.02),
(1, 5, 0.05),
(2, 1, 0.7),
(2, 2, 0.1),
(2, 5, 0.05);

INSERT INTO Purchases (PurchaseID, SupplierID, PurchaseDate)
VALUES
(1, 1, '2026-11-16'),
(2, 2, '2026-11-16');


INSERT INTO PurchaseItems
(PurchaseItemID, PurchaseID, SupplierID, SupplierIngredientID, QuantityKg, PricePerKg)
VALUES
(1, 1, 1, 1, 25, 12.50),
(2, 1, 1, 2, 10, 15.00),
(3, 2, 2, 3, 5, 85.00),
(4, 2, 2, 4, 2, 120.00),
(5, 2, 2, 5, 3, 45.00);


INSERT INTO Inventory (IngredientID, StockKg, MinimumKg)
VALUES
(1, 8, 10),
(2, 6, 5),
(3, 2, 3),
(4, 1, 1),
(5, 0.5, 1);
