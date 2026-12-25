# Testresultat för Inlämning 3

## C# / Avalonia
.NET SDK 8.0.408. Domain, Application, Infrastructure och Presentation kompilerade utan fel eller varningar.
Appens båda flikar öppnades och renderades med Avalonia Headless 11.2.3 med simulerade tjänster. Inter-fontpaketet ingår för läsbara kontrolltexter.

## PostgreSQL
Följande SQL testades i en lokal PostgreSQL-motor (PGlite):
- 01_CreateDatabase.sql: godkänt
- 02_InsertTestData.sql: godkänt
- 03_Verify.sql: godkänt
- 04_TestCrudRollback.sql: godkänt
- Ny råvara tillsammans med leverantörsartikel i samma SQL-sats: godkänt
- Prisuppdatering, leverantörsbyte och borttagning med NULL: godkänt
- Råvaru- och inköpsrader kvar efter leverantörens borttagning: godkänt

## Kvar att verifiera lokalt
Utvecklingsmiljön här var Linux; en fullständig end-to-end-körning i Windows mot din egen Npgsql/PostgreSQL-anslutning är inte verifierad. Ange din anslutningssträng och följ testlistan i README.
