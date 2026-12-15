# Gym Management • MVC Session 04

Open GymManagement.sln in Visual Studio with the ASP.NET workload and .NET 8 SDK. Restore NuGet packages, then press Ctrl+F5. The default connection uses Windows authentication on the local SQL Server instance (.) and reuses GymSession02. No new migration is needed. AutoMapper 16.3 may log a license reminder during development.

## Demo

- /Plan lists plans. Activate or deactivate by POST. Only active plans can be edited.
- /Member lists members. Add, search, view, update contact details and delete after confirmation. Details show the latest membership. Active memberships block deletion.
- /Trainer lists trainers. Add a trainer with a specialty. Hire date defaults to today. Only contact details, address and specialty can be edited. The confirmation screen follows slide 78 and protects all recorded sessions, including future ones as required by slide 73.
- The membership and session menu labels are placeholders. Only plans have seed data.

## Code walkthrough

Start with TrainerController.Create. MVC validates the form. TrainerService checks for an existing email or phone within Trainers. GymProfile maps the input to a Trainer and its address. TrainerRepository saves it. The redirect shows a one-time message. Edit maps onto the tracked entity so the original identity and hire date stay intact. Member uses the same pattern.

## Checks

Create a test trainer with a unique email and Egyptian mobile number. Try the same phone again. Edit the specialty, refresh Details, then cancel a deletion. Finally confirm deletion of the test record. Try a missing ID and a plan duration above 365. Use test data only.
