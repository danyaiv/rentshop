# rentshop
Course work C#

docker run --name rent-postgres -e POSTGRES_USER=postgres -e POSTGRES_PASSWORD=postgres -e POSTGRES_DB=rent_db_final -p 5432:5432 -d postgres:17

dotnet run --project app/app.csproj