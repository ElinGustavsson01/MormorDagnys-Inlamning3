
BEGIN;

DO $$
DECLARE
    supplier_a INTEGER;
    supplier_b INTEGER;
    ingredient INTEGER;
    offer INTEGER;
    address_count INTEGER;
BEGIN
    INSERT INTO suppliers(name) VALUES ('Testleverantör A') RETURNING supplier_id INTO supplier_a;
    INSERT INTO suppliers(name) VALUES ('Testleverantör B') RETURNING supplier_id INTO supplier_b;
    INSERT INTO addresses(supplier_id,street,postal_code,city)
        VALUES(supplier_a,'Testgatan 1','000 00','Testort');
    INSERT INTO ingredients(name) VALUES ('Testvara - ' || txid_current()::text)
        RETURNING ingredient_id INTO ingredient;
    INSERT INTO supplier_ingredients(supplier_id,ingredient_id,article_number,price_per_kg)
        VALUES (supplier_a,ingredient,'TEST-CRUD',10.50) RETURNING supplier_ingredient_id INTO offer;

    UPDATE supplier_ingredients SET price_per_kg = 12.75 WHERE supplier_ingredient_id = offer;
    IF NOT EXISTS (SELECT 1 FROM supplier_ingredients WHERE supplier_ingredient_id=offer AND price_per_kg=12.75) THEN
        RAISE EXCEPTION 'Priset uppdaterades inte';
    END IF;

    UPDATE supplier_ingredients SET supplier_id = supplier_b WHERE supplier_ingredient_id = offer;
    IF NOT EXISTS (SELECT 1 FROM supplier_ingredients WHERE supplier_ingredient_id=offer AND supplier_id=supplier_b) THEN
        RAISE EXCEPTION 'Leverantören uppdaterades inte';
    END IF;

    DELETE FROM suppliers WHERE supplier_id=supplier_b;
    IF NOT EXISTS (SELECT 1 FROM supplier_ingredients WHERE supplier_ingredient_id=offer AND supplier_id IS NULL) THEN
        RAISE EXCEPTION 'Leverantörens borttagning gav inte NULL';
    END IF;
    IF NOT EXISTS (SELECT 1 FROM ingredients WHERE ingredient_id=ingredient) THEN
        RAISE EXCEPTION 'Råvaran raderades';
    END IF;

    DELETE FROM suppliers WHERE supplier_id=supplier_a;
    SELECT count(*) INTO address_count FROM addresses WHERE supplier_id=supplier_a;
    IF address_count <> 0 THEN
        RAISE EXCEPTION 'Leverantörens adress raderades inte';
    END IF;
    RAISE NOTICE 'Samtliga CRUD- och relationstester godkända.';
END $$;

ROLLBACK;
