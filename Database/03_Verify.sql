
SELECT s.supplier_id, s.name, a.street, a.postal_code, a.city
FROM suppliers s LEFT JOIN addresses a USING (supplier_id)
ORDER BY s.name;


SELECT si.supplier_ingredient_id, i.name AS raw_material, si.article_number,
       si.price_per_kg, s.name AS supplier
FROM supplier_ingredients si
JOIN ingredients i USING (ingredient_id)
LEFT JOIN suppliers s USING (supplier_id)
ORDER BY i.name, s.name;


