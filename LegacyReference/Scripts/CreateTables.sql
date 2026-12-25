
PRAGMA foreign_keys = ON;


CREATE TABLE IF NOT EXISTS Suppliers (
    SupplierID INTEGER PRIMARY KEY,
    Name TEXT NOT NULL,
    Address TEXT NOT NULL,
    ContactPerson TEXT NOT NULL,
    Phone TEXT NOT NULL,
    Email TEXT NOT NULL
);


CREATE TABLE IF NOT EXISTS Ingredients (
    IngredientID INTEGER PRIMARY KEY,
    Name TEXT NOT NULL UNIQUE
);

CREATE TABLE IF NOT EXISTS SupplierIngredients (
    SupplierIngredientID INTEGER PRIMARY KEY,
    SupplierID INTEGER NOT NULL,
    IngredientID INTEGER NOT NULL,
    ArticleNumber TEXT NOT NULL,
    PricePerKg REAL NOT NULL CHECK (PricePerKg >= 0),

    FOREIGN KEY (SupplierID)
        REFERENCES Suppliers(SupplierID),

    FOREIGN KEY (IngredientID)
        REFERENCES Ingredients(IngredientID),

    UNIQUE (SupplierID, IngredientID),
    UNIQUE (SupplierID, ArticleNumber),
    UNIQUE (SupplierIngredientID, SupplierID)
);


CREATE TABLE IF NOT EXISTS Products (
    ProductID INTEGER PRIMARY KEY,
    Name TEXT NOT NULL UNIQUE
);


CREATE TABLE IF NOT EXISTS Recipes (
    ProductID INTEGER NOT NULL,
    IngredientID INTEGER NOT NULL,
    QuantityKg REAL NOT NULL CHECK (QuantityKg > 0),

    PRIMARY KEY (ProductID, IngredientID),

    FOREIGN KEY (ProductID)
        REFERENCES Products(ProductID),

    FOREIGN KEY (IngredientID)
        REFERENCES Ingredients(IngredientID)
);


CREATE TABLE IF NOT EXISTS Purchases (
    PurchaseID INTEGER PRIMARY KEY,
    SupplierID INTEGER NOT NULL,
    PurchaseDate TEXT NOT NULL,

    FOREIGN KEY (SupplierID)
        REFERENCES Suppliers(SupplierID),

    UNIQUE (PurchaseID, SupplierID)
);

CREATE TABLE IF NOT EXISTS PurchaseItems (
    PurchaseItemID INTEGER PRIMARY KEY,
    PurchaseID INTEGER NOT NULL,
    SupplierID INTEGER NOT NULL,
    SupplierIngredientID INTEGER NOT NULL,
    QuantityKg REAL NOT NULL CHECK (QuantityKg > 0),
    PricePerKg REAL NOT NULL CHECK (PricePerKg >= 0),

    FOREIGN KEY (PurchaseID, SupplierID)
        REFERENCES Purchases(PurchaseID, SupplierID),

    FOREIGN KEY (SupplierIngredientID, SupplierID)
        REFERENCES SupplierIngredients(SupplierIngredientID, SupplierID)
);


CREATE TABLE IF NOT EXISTS Inventory (
    IngredientID INTEGER PRIMARY KEY,
    StockKg REAL NOT NULL DEFAULT 0 CHECK (StockKg >= 0),
    MinimumKg REAL NOT NULL DEFAULT 0 CHECK (MinimumKg >= 0),

    FOREIGN KEY (IngredientID)
        REFERENCES Ingredients(IngredientID)
);
