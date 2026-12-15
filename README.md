# Gym Management • MVC Session 05

Open GymManagement.sln in Visual Studio with the ASP.NET workload, .NET 8 SDK and a local SQL Server default instance. Restore packages and press Ctrl+F5. Windows authentication connects to GymSession02. Existing Session 04 tables already contain the photo, session and membership fields. Only plans are seeded. AutoMapper may display a development license notice.

## Sessions

1. Add a trainer under Trainers. Open Sessions and choose Schedule session.
2. Schedule Yoga for tomorrow from 10:00 to 11:00, capacity 12. Check the trainer and time in Details.
3. Try a second class with the same trainer from 10:30 to 11:30. It overlaps. A class starting at 11:00 is allowed.
4. Edit the first class and try capacities 0, 1, 25 and 26. Only 1 through 25 are valid. Try an end time equal to the start time.
5. For a live status check, create a short class starting two minutes from now and ending two minutes later. Refresh before, during and after it.

| Status | Edit | Delete |
| --- | --- | --- |
| Upcoming | Yes | Yes |
| Ongoing | No | No |
| Completed | No | Yes |

Status follows the server clock and is calculated when a page is requested. The delete rule follows slide 54. Delete requires confirmation and POST. The service checks the stored record again when the form is submitted.

### Follow a request through the code

- SessionController accepts the form and checks ModelState. SelectList supplies the trainer choices.
- SessionService checks the dates, trainer, capacity and schedule. It returns a message for invalid data and null for success.
- SessionRepository extends GenericRepository and uses Include to load the trainer. Two intervals overlap when the new start is before the old end and the new end is after the old start. An edit excludes its own row.
- SessionForm contains editable fields. SessionViewModel also supplies the trainer name, computed status and available actions.

## Memberships and photos

Register a member with an optional PNG or JPEG up to 5 MB. Pictures are saved in members/ outside wwwroot. Keep this directory out of Git. The database only stores the generated file name. Editing without a file retains the old photo.

Choose a member and active plan. A blank start date means today. Renewals queue behind existing subscriptions. Cancelling a future membership removes it. Cancelling a started membership ends it immediately and preserves the record. Test with sample data.
