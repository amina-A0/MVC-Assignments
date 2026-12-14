# Gym Management • MVC Session 02

Open GymManagement.sln in Visual Studio 2022 with the ASP.NET workload, .NET 8 SDK and SQL Server Express LocalDB installed. Press Ctrl+F5, or run these commands from the project folder.

    dotnet restore
    dotnet run

Open the printed URL and append /Plan. On first run EF Core applies InitialCreate to GymSession02 and loads four plans from Data/plans.json if Plans is empty. For a different SQL Server instance, set ConnectionStrings__DefaultConnection locally. Use a dedicated demo database.

PlanController receives GymDbContext through constructor injection. OrderBy builds an IQueryable that SQL Server sorts when ToList runs. The resulting List<Plan> is passed to Views/Plan/Index.cshtml. Razor loops over the list and renders a card for each plan inside the shared layout.

This session covers listing plans only. The remaining sidebar entries are placeholders. Editing, activation and other modules are outside this demo.
