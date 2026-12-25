# Databasdesign – PostgreSQL

Detta är den uppdaterade modellen från Inlämning 2. Tabellen Address har flyttats ut från Suppliers och motsvaras av `addresses`. Råvaror heter `ingredients` i databasen. Det normaliserade många-till-många-sambandet från tidigare uppgift behålls via `supplier_ingredients`.

```mermaid
erDiagram
    SUPPLIERS ||--o| ADDRESSES : has
    SUPPLIERS o|--o{ SUPPLIER_INGREDIENTS : offers
    INGREDIENTS ||--o{ SUPPLIER_INGREDIENTS : identified_by
    PRODUCTS ||--o{ RECIPES : contains
    INGREDIENTS ||--o{ RECIPES : used_in
    SUPPLIERS o|--o{ PURCHASES : receives
    PURCHASES ||--o{ PURCHASE_ITEMS : contains
    SUPPLIER_INGREDIENTS o|--o{ PURCHASE_ITEMS : references
    INGREDIENTS ||--o| INVENTORY : stocked_in

    SUPPLIERS {
        integer supplier_id PK
        varchar name
        varchar contact_person
        varchar phone
        varchar email
    }
    ADDRESSES {
        integer address_id PK
        integer supplier_id FK,UK
        varchar street
        varchar postal_code
        varchar city
    }
    INGREDIENTS {
        integer ingredient_id PK
        varchar name UK
    }
    SUPPLIER_INGREDIENTS {
        integer supplier_ingredient_id PK
        integer supplier_id FK "NULL tillåtet"
        integer ingredient_id FK
        varchar article_number
        numeric price_per_kg
    }
    PRODUCTS {
        integer product_id PK
        varchar name UK
    }
    RECIPES {
        integer product_id PK,FK
        integer ingredient_id PK,FK
        numeric quantity_kg
    }
    PURCHASES {
        integer purchase_id PK
        integer supplier_id FK "NULL tillåtet"
        date purchase_date
    }
    PURCHASE_ITEMS {
        integer purchase_item_id PK
        integer purchase_id FK
        integer supplier_ingredient_id FK "NULL tillåtet"
        numeric quantity_kg
        numeric price_per_kg
    }
    INVENTORY {
        integer ingredient_id PK,FK
        numeric stock_kg
        numeric minimum_kg
    }
```

## Viktiga relationer

- `addresses.supplier_id` är unik och använder ON DELETE CASCADE. En leverantör har högst en adressrad.
- `supplier_ingredients.supplier_id` är nullable och använder ON DELETE SET NULL. Ingrediensen, priset och artikelnumret bevaras vid borttagning av en leverantör.
- Unika index för (supplier_id, ingredient_id) och (supplier_id, article_number) när leverantören finns förhindrar dubletter.
- `purchases.supplier_id` använder ON DELETE SET NULL för att bevara gamla inköp. Inköpsraden refererar till inköpet och leverantörsartikeln, och har ett eget historiskt pris. Den redundanta supplier_id-kolumnen från den gamla PurchaseItems-tabellen behövs inte.
- PostgreSQL använder identity-kolumner, DATE och NUMERIC i stället för SQLite-specifika typer och PRAGMA.
