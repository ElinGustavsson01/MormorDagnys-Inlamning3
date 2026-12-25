
PRAGMA foreign_keys = ON;


PRAGMA foreign_keys;


SELECT 'TEST 1 - Leverantor saknas' AS Test;

INSERT INTO SupplierIngredients
(SupplierID, IngredientID, ArticleNumber, PricePerKg)
VALUES (999, 1, 'TEST001', 20);


SELECT 'TEST 2 - Ravara saknas' AS Test;

INSERT INTO Recipes
(ProductID, IngredientID, QuantityKg)
VALUES (1, 999, 0.5);


SELECT 'TEST 3 - Inkop med ogiltig leverantor' AS Test;

INSERT INTO Purchases
(SupplierID, PurchaseDate)
VALUES (999, '2026-11-16');


PRAGMA foreign_key_check;

