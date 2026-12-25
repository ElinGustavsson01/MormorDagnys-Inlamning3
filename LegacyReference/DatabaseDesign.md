
# Mormor Dagnys - Databasdesign

```mermaid
erDiagram
    Suppliers ||--o{ SupplierIngredients : sells
    Ingredients ||--o{ SupplierIngredients : supplied_by
    Products ||--o{ Recipes : has
    Ingredients ||--o{ Recipes : included_in
    Suppliers ||--o{ Purchases : receives
    Purchases ||--o{ PurchaseItems : contains
    SupplierIngredients ||--o{ PurchaseItems : purchased_as
    Ingredients ||--o| Inventory : stocked_in

    Suppliers {
        INTEGER SupplierID PK
        TEXT Name
        TEXT Address
        TEXT ContactPerson
        TEXT Phone
        TEXT Email
    }

    Ingredients {
        INTEGER IngredientID PK
        TEXT Name
    }

    SupplierIngredients {
        INTEGER SupplierIngredientID PK
        INTEGER SupplierID FK
        INTEGER IngredientID FK
        TEXT ArticleNumber
        REAL PricePerKg
    }

    Products {
        INTEGER ProductID PK
        TEXT Name
    }

    Recipes {
        INTEGER ProductID PK,FK
        INTEGER IngredientID PK,FK
        REAL QuantityKg
    }

    Purchases {
        INTEGER PurchaseID PK
        INTEGER SupplierID FK
        TEXT PurchaseDate
    }

    PurchaseItems {
        INTEGER PurchaseItemID PK
        INTEGER PurchaseID FK
        INTEGER SupplierID FK
        INTEGER SupplierIngredientID FK
        REAL QuantityKg
        REAL PricePerKg
    }
    Inventory {
        INTEGER IngredientID PK,FK
        REAL StockKg
        REAL MinimumKg
    }
