# StudyPro user guide

## Create an account and sign in

1. Open the StudyPro site and choose **Register**.
2. Enter your name, date of birth, email, and password. The password must satisfy the validation shown by the form.
3. Submit the form. StudyPro returns you to sign-in after creating the account.
4. Sign in with the same email and password. The session uses an authentication cookie.

## Manage assignments

1. Open **My assignments** and choose **Add assignment**.
2. Enter a title, course code/name, description, due date, priority, and status.
3. Choose **Create assignment**. The assignment appears in the list and, when due within seven days, in the upcoming-work section.
4. Use the course, priority, and status filters to narrow the list. Choose **Clear** to remove filters.
5. Choose **Edit** to change an assignment, including its status.
6. Choose **Delete** and confirm on the next page to remove an assignment.

Assignments belong to the signed-in student. A student cannot read, edit, or delete another student's assignment.

## View courses

1. Open **My courses** to see the course names used by your assignments.
2. Choose **View course assignments** to open the assignment list filtered to that course.
3. Add a new assignment with a course name to make that course appear in the list.

StudyPro derives this overview from assignments; it does not create standalone course records.

## Manage study notes

1. Open **My notes** and enter a title and note text.
2. Choose **Save note** to store it in your account.
3. Choose **Edit** to update a saved note or **Delete** to remove it.

Notes are private to the signed-in student.

## Use the study planner

Open **Study planner** to view overdue assignments and non-completed assignments due within the next 30 days, ordered by due date. Choose an assignment title to edit it. Completed assignments are omitted.

## Understand the dashboard

- **Completed** counts assignments marked Completed.
- **Pending** counts assignments that are not complete and are not overdue.
- **Overdue** counts incomplete assignments whose due date has passed.
- **Upcoming assignments** includes incomplete work due today through the next seven days and sorts by due date.
- **Recently completed** shows the most recently completed assignments.

Changing an assignment from an incomplete status to Completed records its completion time. Changing it back to an incomplete status clears that completion time.

## Sign out

Choose **Log out**, then confirm the sign-out action.

## Troubleshooting

- **I just registered. Why am I not on the dashboard?** Registration returns you to the sign-in page. Sign in with the email and password you registered.
- **I cannot find an assignment.** Clear the filters and check the course, due date, and status. The dashboard's upcoming list includes only incomplete assignments due within the next seven days.
- **The application does not start after cloning.** From the repository root, restore packages, apply the EF Core migrations, then run the app. The exact commands are in the README.
- **A local page looks unstyled.** Run the app in the Development environment, then reload the page.
- **I see an error after signing in.** Reload once. If it continues, report the page and steps to the team without sharing your password.
