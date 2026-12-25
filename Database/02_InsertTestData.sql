
BEGIN;

INSERT INTO suppliers (supplier_id, name, contact_person, phone, email) VALUES
(1, 'Kvarn AB', 'Anna Svensson', '031123456', 'anna@kvarn.se'),
(2, 'Bagerigrossisten AB', 'Erik Larsson', '031654321', 'erik@bagerigrossisten.se')
ON CONFLICT (supplier_id) DO NOTHING;

INSERT INTO addresses (supplier_id, street, postal_code, city) VALUES
(1, 'Kvarngatan 10', '411 01', 'Göteborg'),
(2, 'Industrivägen 5', '417 05', 'Göteborg')
ON CONFLICT (supplier_id) DO NOTHING;

INSERT INTO ingredients (ingredient_id, name) VALUES
(1, 'Vetemjöl'), (2, 'Socker'), (3, 'Smör'), (4, 'Kanel'), (5, 'Jäst')
ON CONFLICT (ingredient_id) DO NOTHING;

INSERT INTO supplier_ingredients (supplier_ingredient_id, supplier_id, ingredient_id, article_number, price_per_kg) VALUES
(1, 1, 1, 'MJ001', 12.50), (2, 1, 2, 'SO001', 15.00),
(3, 2, 3, 'SM001', 85.00), (4, 2, 4, 'KA001', 120.00),
(5, 2, 5, 'JA001', 45.00), (6, 2, 1, 'MJ002', 13.50)
ON CONFLICT (supplier_ingredient_id) DO NOTHING;

INSERT INTO products (product_id, name) VALUES (1, 'Kanelbullar'), (2, 'Vetebröd')
ON CONFLICT (product_id) DO NOTHING;

INSERT INTO recipes (product_id, ingredient_id, quantity_kg) VALUES
(1,1,0.5),(1,2,0.1),(1,3,0.1),(1,4,0.02),(1,5,0.05),
(2,1,0.7),(2,2,0.1),(2,5,0.05)
ON CONFLICT (product_id, ingredient_id) DO NOTHING;

INSERT INTO purchases (purchase_id, supplier_id, purchase_date) VALUES
(1,1,DATE '2026-11-16'), (2,2,DATE '2026-11-16')
ON CONFLICT (purchase_id) DO NOTHING;

INSERT INTO purchase_items (purchase_item_id, purchase_id, supplier_ingredient_id, quantity_kg, price_per_kg) VALUES
(1,1,1,25,12.50),(2,1,2,10,15.00),(3,2,3,5,85.00),(4,2,4,2,120.00),(5,2,5,3,45.00)
ON CONFLICT (purchase_item_id) DO NOTHING;

INSERT INTO inventory (ingredient_id, stock_kg, minimum_kg) VALUES
(1,8,10),(2,6,5),(3,2,3),(4,1,1),(5,0.5,1)
ON CONFLICT (ingredient_id) DO NOTHING;


SELECT setval(pg_get_serial_sequence('suppliers','supplier_id'), GREATEST((SELECT COALESCE(MAX(supplier_id),1) FROM suppliers),1));
SELECT setval(pg_get_serial_sequence('ingredients','ingredient_id'), GREATEST((SELECT COALESCE(MAX(ingredient_id),1) FROM ingredients),1));
SELECT setval(pg_get_serial_sequence('supplier_ingredients','supplier_ingredient_id'), GREATEST((SELECT COALESCE(MAX(supplier_ingredient_id),1) FROM supplier_ingredients),1));
SELECT setval(pg_get_serial_sequence('products','product_id'), GREATEST((SELECT COALESCE(MAX(product_id),1) FROM products),1));
SELECT setval(pg_get_serial_sequence('purchases','purchase_id'), GREATEST((SELECT COALESCE(MAX(purchase_id),1) FROM purchases),1));
SELECT setval(pg_get_serial_sequence('purchase_items','purchase_item_id'), GREATEST((SELECT COALESCE(MAX(purchase_item_id),1) FROM purchase_items),1));

COMMIT;
