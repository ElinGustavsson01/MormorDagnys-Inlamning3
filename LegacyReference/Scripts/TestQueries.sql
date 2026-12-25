
PRAGMA foreign_keys = ON;


SELECT * FROM Suppliers;


SELECT * FROM Ingredients;


SELECT
    s.Name AS Leverantor,
    i.Name AS Ravara,
    si.ArticleNumber AS Artikelnummer,
    si.PricePerKg AS PrisPerKg
FROM SupplierIngredients si
JOIN Suppliers s ON si.SupplierID = s.SupplierID
JOIN Ingredients i ON si.IngredientID = i.IngredientID
ORDER BY s.Name, i.Name;


SELECT
    p.Name AS Produkt,
    i.Name AS Ravara,
    r.QuantityKg AS MangdKg
FROM Recipes r
JOIN Products p ON r.ProductID = p.ProductID
JOIN Ingredients i ON r.IngredientID = i.IngredientID
ORDER BY p.Name, i.Name;


SELECT DISTINCT
    p.Name AS Produkt,
    s.Name AS Leverantor
FROM Products p
JOIN Recipes r ON p.ProductID = r.ProductID
JOIN SupplierIngredients si ON r.IngredientID = si.IngredientID
JOIN Suppliers s ON si.SupplierID = s.SupplierID
ORDER BY p.Name, s.Name;

SELECT
    pu.PurchaseID AS InkopID,
    pu.PurchaseDate AS Datum,
    s.Name AS Leverantor,
    i.Name AS Ravara,
    pi.QuantityKg AS MangdKg,
    pi.PricePerKg AS PrisPerKg,
    ROUND(pi.QuantityKg * pi.PricePerKg, 2) AS TotalPris
FROM Purchases pu
JOIN Suppliers s ON pu.SupplierID = s.SupplierID
JOIN PurchaseItems pi ON pu.PurchaseID = pi.PurchaseID
JOIN SupplierIngredients si
    ON pi.SupplierIngredientID = si.SupplierIngredientID
JOIN Ingredients i ON si.IngredientID = i.IngredientID
ORDER BY pu.PurchaseID;


SELECT
    i.Name AS Ravara,
    inv.StockKg AS LagerKg,
    inv.MinimumKg AS MiniminivaKg
FROM Inventory inv
JOIN Ingredients i ON inv.IngredientID = i.IngredientID
ORDER BY i.Name;


SELECT
    i.Name AS Ravara,
    inv.StockKg AS LagerKg,
    inv.MinimumKg AS MiniminivaKg,
    ROUND(inv.MinimumKg - inv.StockKg, 2) AS SaknasKg
FROM Inventory inv
JOIN Ingredients i ON inv.IngredientID = i.IngredientID
WHERE inv.StockKg < inv.MinimumKg
ORDER BY i.Name;
