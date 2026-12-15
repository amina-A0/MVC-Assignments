# Gym Management • MVC Session 06

## Run in Visual Studio

Open GymManagement.sln with .NET 8, the ASP.NET workload and SQL Server (default local instance, Windows authentication). Restore NuGet packages. Choose the GymManagement launch profile and press Ctrl+F5. The Development profile uses http://localhost:5186 and applies the AddGymIdentity migration to GymSession02. The original five gym tables stay in place. For the changes package, copy its contents into the Session 05 project root first, beside GymManagement.csproj.

Use Win+R and enter %LOCALAPPDATA%\GymManagement06 on the computer that first created the users. Each development account gets a unique random password when seeded. The files contain initial passwords only. Store them privately and remove the files after use. Restarting does not overwrite existing passwords. There is no public registration.

| Sign-in email | Role | Initial password file |
| --- | --- | --- |
| Admin@gym.com | SuperAdmin | GymAdmin.txt |
| desk@gym.com | Admin | FrontDesk.txt |

Both roles can manage the gym. Non-staff accounts are denied access. The development preview is for a private, local demo only.

## Try the demo

1. Open /Session while signed out. Log in with the staff email and check that you return to Sessions.
2. Open Dashboard. Add a member and assign an active plan. Active members count distinct people with a current membership. Future renewals do not count twice. With no members the coverage is 0%.
3. Log out. Request a link from Forgot password. The same confirmation is shown for any valid email. For a registered address the local demo writes Reset.html in the same private folder. Open it, click the link and choose a new password. A link expires after two hours or a successful reset. Delete the preview when done. Changing the password does not update the original text file.
4. Test the new password. Five failed attempts temporarily lock that account for five minutes. Logout is POST only.

## Optional real email

Local preview sends no message. To test real delivery use an HTTPS launch URL and a recipient you control. Before the first seed, use Manage User Secrets in Visual Studio to set Seed:GymAdminEmail or Seed:FrontDeskEmail to your own test mailbox. Existing accounts are never overwritten. MailKit does not deliver to the placeholder gym.com addresses. Use a fresh test database for a different seed if needed.

In User Secrets set MailSettings:UseSmtp to true, MailSettings:BaseUrl to your trusted HTTPS origin, MailSettings:Sender to your sending Gmail address and MailSettings:Password to a Gmail app password. Host defaults to smtp.gmail.com, port 587 with STARTTLS. Keep real credentials outside Git. Outside Development set Seed:GymAdmin and Seed:FrontDesk securely before creating accounts. The local preview and automatic password files are development-only.

## Code map

- AnalyticsService uses CountAsync for dashboard totals and session states.
- GymDbContext inherits IdentityDbContext. IdentitySeeder creates two staff users and roles.
- AccountController handles login, local redirects, logout and reset tokens.
- EmailService reads MailSettings via IOptions and selects local preview or SMTP.
- _AuthLayout is separate from the authenticated dashboard layout.
