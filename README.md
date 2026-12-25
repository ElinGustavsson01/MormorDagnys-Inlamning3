# Mormor Dagnys Konditori – Inlämning 3

Avalonia-applikation i C# med PostgreSQL. Två vyer för att hantera leverantörer och råvaror, i en rosa konditoridesign.

## 1. Öppna projektet

1. Packa upp ZIP-filen till **en ny mapp**. Blanda inte ihop den med en tidigare version.
2. Öppna VS Code och välj **File → Open Folder**. Välj den uppackade mappen som innehåller `MormorDagnys.sln`.
3. Öppna terminalen (Terminal → New Terminal).
4. Kontrollera SDK-versionen med `dotnet --version`. Projektet använder .NET 8.

## 2. PostgreSQL

### Om du redan skapade databasen från den tidigare ZIP-versionen

Använd den befintliga PostgreSQL-databasen. Kör inte testdata en gång till på en databas där du gjort egna ändringar.
Kontrollera vid behov med `Database/03_Verify.sql` att tabellerna och uppgifterna finns.

### Om du inte har någon PostgreSQL-databas ännu

**Lokal PostgreSQL eller pgAdmin:**

1. Anslut till PostgreSQL-serverns standarddatabas `postgres`.
2. Kör innehållet i `Database/00_CreateDatabase.sql` som ett separat kommando. Det skapar databasen `mormor_dagnys`.
3. Anslut sedan till databasen **mormor_dagnys**.
4. Kör hela `Database/01_CreateDatabase.sql` i SQL-editorn.
5. Kör hela `Database/02_InsertTestData.sql` (endast på en ny testdatabas).
6. Kör `Database/03_Verify.sql` för att visa leverantörer och råvaror.
7. Valfritt: kör `Database/04_TestCrudRollback.sql` i en testdatabas. Testet skapar och uppdaterar testposter, kontrollerar NULL vid borttagning och återställer tabelländringarna med ROLLBACK. Identity-räknarna kan däremot gå framåt.

**Neon:** Om du använder en PostgreSQL-databas i Neon behöver du inte skapa en lokal databas. Skapa eller välj en databas i Neon, anslut till den och kör steg 4–7. Kopiera värdena för värd, databas, användarnamn och lösenord från din anslutningsinformation.

## 3. Koppla applikationen till databasen

### Enklaste sättet: lokal anslutningsfil

I mappen `MormorDagnys.Presentation`:

1. Kopiera `connection.example.txt` och döp kopian till `connection.local.txt`.
2. Öppna kopian och ange rätt värden. För lokal PostgreSQL, exempel:

```text
Host=localhost;Port=5432;Database=mormor_dagnys;Username=postgres;Password=DITT_LÖSENORD
```

För Neon, exempel (byt ut alla värden):

```text
Host=DIN_NEON_HOST;Port=5432;Database=DIN_DATABAS;Username=DIN_ANVÄNDARE;Password=DITT_LÖSENORD;SSL Mode=Require
```

Använd en Npgsql-anslutningssträng med nyckel/värde-format, inte en postgresql://-URL. Spara filen.
Den kopieras automatiskt till programmets byggmapp. `connection.local.txt` är ignorerad av Git.

Alternativt kan du sätta miljövariabeln i **Git Bash** innan du bygger eller kör:

```bash
export MORMOR_DAGNYS_CONNECTION='Host=localhost;Port=5432;Database=mormor_dagnys;Username=postgres;Password=DITT_LÖSENORD'
```

Miljövariabeln har företräde. Om ingen inställning finns provar appen lokal PostgreSQL med exempellösenordet `postgres`.

**Lägg aldrig riktiga lösenord i GitHub eller i en inlämning.**

## 4. Bygg och starta

Stå i mappen med solution-filen i terminalen:

```bash
dotnet restore
dotnet build
dotnet run --project MormorDagnys.Presentation
```

Om du får fel om projektet saknas, kontrollera att du öppnat rätt mapp med `MormorDagnys.sln`.
Om programmet öppnas men inte visar några poster, kontrollera statusraden längst ned: den visar databasfel om anslutningen inte fungerar. Rätta anslutningen, stäng programmet och bygg/kör igen.

## 5. Projektens ansvar (VG)

| Projekt | Ansvar |
| --- | --- |
| MormorDagnys.Domain | Entities och repository-interface, inklusive `IGenericRepository<TEntity>`. |
| MormorDagnys.Application | Services, validering och omvandling från Entities till DTO:er. |
| MormorDagnys.Infrastructure | PostgreSQL, parametriserade SQL-frågor och repository-implementationer. |
| MormorDagnys.Presentation | Avalonia-gränssnittet; arbetar med service-interface och DTO:er. |

Repository Pattern används för leverantörer, ingredienser och leverantörsartiklar.
`ISupplierIngredientRepository` utökar det generiska repositoryt för att spara ny råvara och leverantörsartikel atomärt.
Beroenden kopplas samman med Dependency Injection i `App.axaml.cs`.
Specification Pattern är inte implementerat, eftersom det inte krävs.

## 6. Databasdesign

Den tidigare uppgiften använde SQLite. PostgreSQL-versionen behåller Suppliers, Ingredients, SupplierIngredients, Products, Recipes, Purchases, PurchaseItems och Inventory. Adresser ligger nu i tabellen `addresses`, enligt lärarens kommentar. Se `DatabaseDesign.md`.

- En råvara kan ha flera leverantörer precis som i den tidigare normaliserade modellen.
- Därför visar råvaruvyn en rad per leverantörsartikel i `supplier_ingredients`. Vetemjöl kan till exempel förekomma två gånger med olika priser och leverantörer.
- Råvaran kan förlora sin leverantör utan att raderas. `supplier_ingredients.supplier_id` är nullable, och relationen har `ON DELETE SET NULL`.
- Historiska inköp behålls när en leverantör tas bort. Inköpsradernas pris är ett sparat historiskt pris, inte det aktuella priset.
- Vid byte av leverantör behålls artikelnumret; om den nya leverantören redan har samma råvara eller artikelnummer måste en annan leverantör väljas.
- De tidigare SQLite-filerna finns i `LegacyReference` endast för referens. Applikationen använder inte SQLite.
- Testdata motsvarar den tidigare uppgiftens exempel. Postnummer är exempelvärden, eftersom de inte fanns separat i originalet.

## 7. Checklista före inlämning

- [ ] `dotnet build` visar Build succeeded.
- [ ] Leverantörsvyn visar testleverantörerna.
- [ ] Råvaruvyn visar namn, artikelnummer, pris och leverantör.
- [ ] Skapa en testleverantör.
- [ ] Skapa en ny råvara och välj testleverantören.
- [ ] Markera den nya råvaran och uppdatera priset.
- [ ] Byt leverantör till en annan leverantör och kontrollera att namnet uppdateras.
- [ ] Byt tillbaka till testleverantören.
- [ ] Ta bort testleverantören och kontrollera att råvaran fortfarande finns med "Ingen leverantör".
- [ ] Kontrollera i PostgreSQL med `Database/03_Verify.sql` att kolumnen supplier_id är NULL.
- [ ] Kör `Database/04_TestCrudRollback.sql` i en testdatabas.
- [ ] Kontrollera att inga riktiga lösenord finns i inlämningen.

## Verifiering av denna version

- Byggd med .NET SDK 8.0.408: alla fyra projekt, 0 fel och 0 varningar.
- Båda Avalonia-flikarna öppnades och renderades i ett headless-test med exempeldata och simulerade tjänster.
- Databasskript 01–04 och SQL för att skapa en råvara med leverantör, ändra pris, byta leverantör samt radera leverantören testades med en lokal PostgreSQL-motor (PGlite).

Testerna verifierar bygget, gränssnittets uppstart och SQL-beteendet, men är inte ett fullständigt test mot din egen PostgreSQL-server på Windows. Anslut till din databas och kör checklistan ovan innan inlämning.
