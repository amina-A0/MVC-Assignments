# Gym Management • MVC Session 03

Open GymManagement.sln in Visual Studio with .NET 8 and ASP.NET installed. Start the default SQL Server instance (.) with Windows authentication. The app reuses GymSession02, applies pending migrations and seeds plans only if the table is empty. Run with Ctrl+F5 or dotnet run.

Open /Plan and select Edit. The name is read-only. Change the price, duration (1–365 days) or description. Cancel returns without saving. Save redirects to the cards and displays a one-time confirmation. Refresh to check that the changes persist. The other sidebar modules are placeholders.

PlanController receives a scoped IPlanRepository. Listing uses AsNoTracking. Edit loads a tracked plan by route id. UpdatePlanViewModel validates the three editable fields. The POST action copies them onto the plan, updates its timestamp and saves through PlanRepository. No new migration is needed.
