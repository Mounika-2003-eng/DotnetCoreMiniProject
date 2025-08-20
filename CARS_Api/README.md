# C.A.R.S. API (.NET 8, EF Core, SQL Server LocalDB)

## How to run (Visual Studio or CLI)
1) Ensure SQL Server LocalDB is available.
2) Open the `CARS.Api.csproj` in Visual Studio (or `dotnet build`).
3) Update DB (run migrations):
   - Install EF tools if needed: `dotnet tool install --global dotnet-ef`
   - From project folder:
     ```
     dotnet ef migrations add InitialCreate -o Data/Migrations
     dotnet ef database update
     ```
4) Run the API. Swagger UI will be available on the configured launch URL.

Connection string (appsettings.json):
```
Server=(localdb)\MSSQLLocalDB;Database=CarsDb;Trusted_Connection=True;MultipleActiveResultSets=true
```
