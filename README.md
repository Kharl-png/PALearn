<h1 align="center"><span style="color:#0B5494">PALearn</span></h1>

<p align="center"><b><span style="color:#0B5494">A Web-Based Peer-to-Peer<br>Tutoring and Academic Assistance Platform for<br>Students of the Polytechnic University of the Philippines – Manila</span></b></p>

---

<p align="justify"><b><span style="color:#B55E05">PALearn</span></b> is a C# ASP.NET MVC web application that connects PUP students who need academic help with fellow students who are qualified to tutor them. Learners post tutoring requests, verified tutors apply, and both sides handle the session, payment tracking, chat and rating in one place.</p>

<p align="justify">Developed by Group 7 in partial fulfillment of the requirements for <b>COMP 019 – Applications Development and Emerging Technologies</b>, College of Computer and Information Sciences, Polytechnic University of the Philippines (December 2026).</p>

---

<h2 align="center"><span style="color:#0B5494">Team (Group 7)</span></h2>

<p align="center"><b><span style="background-color:#CFE2F3">Adviser</span></b>: Mr. Yuzef Ezeckiel D. Esparrago</p>

<table>
  <thead>
    <tr>
      <th align="center" style="background-color:#CFE2F3">Member</th>
      <th align="center" style="background-color:#CFE2F3">Role</th>
      <th align="center" style="background-color:#CFE2F3">GitHub</th>
    </tr>
  </thead>
  <tbody>
    <tr>
      <td><b><span style="color:#B55E05">Ariola</span></b>, Wiljean Mae G.</td>
      <td align="center">Scrum Master; Business Analyst</td>
      <td align="center"><a href="https://github.com/Wiljean-Mae"><span style="color:#1254CC">@Wiljean-Mae</span></a></td>
    </tr>
    <tr>
      <td><b><span style="color:#B55E05">Bernabe</span></b>, Melfred U.</td>
      <td align="center">Research; Design</td>
      <td align="center"><a href="https://github.com/caramel-123"><span style="color:#1254CC">@caramel-123</span></a></td>
    </tr>
    <tr>
      <td><b><span style="color:#B55E05">Cañelas</span></b>, Leon Angelo Kharl A.</td>
      <td align="center">Full-stack Developer</td>
      <td align="center"><a href="https://github.com/Kharl-png"><span style="color:#1254CC">@Kharl-png</span></a></td>
    </tr>
    <tr>
      <td><b><span style="color:#B55E05">Manuel</span></b>, Catherine Joyce V.</td>
      <td align="center">Back-end Developer;<br>Documentation</td>
      <td align="center"><a href="https://github.com/cinaxinn"><span style="color:#1254CC">@cinaxinn</span></a></td>
    </tr>
    <tr>
      <td><b><span style="color:#B55E05">Morauda</span></b>, Gabriel Ivan T.</td>
      <td align="center">Business Analyst;<br>Documentation</td>
      <td align="center"><a href="https://github.com/ivanuary"><span style="color:#1254CC">@kodigab</span></a></td>
    </tr>
  </tbody>
</table>

<h2><u><b><i><span style="color:#0B5494">Live Website</span></i></b></u></h2>

**Experience PALearn here:**

Click here to visit PALearn: https://palearn-eec0c9a4bqc6czfj.eastasia-01.azurewebsites.net/ 

&nbsp;&nbsp;&nbsp;&nbsp;No installation required. Simply click the link above to access the deployed application.

<h2><u><b><i><span style="color:#0B5494">Objectives</span></i></b></u></h2>

1. <b><span style="color:#B55E05">Personalized</span></b> – Match PUPians with qualified peer tutors based on subject needs, budget, and preferred learning modality.
2. <b><span style="color:#B55E05">Accountable</span></b> – Streamline tutor matching through user verification, tutor applications, secure transactions, and organized communication.
3. <b><span style="color:#B55E05">Learner-Centered</span></b> – Encourage collaborative learning and knowledge-sharing within the PUP community.

<h2><u><b><i><span style="color:#0B5494">Features</span></i></b></u></h2>

<table>
  <thead>
    <tr>
      <th align="center" style="background-color:#CFE2F3">Module</th>
      <th align="center" style="background-color:#CFE2F3">Highlights</th>
    </tr>
  </thead>
  <tbody>
    <tr>
      <td><b><span style="color:#B55E05">Accounts and Verification</span></b></td>
      <td>Gmail registration, Certificate of Registration (COR) upload, Terms and Privacy agreement, avatars, profile management, transaction history</td>
    </tr>
    <tr>
      <td><b><span style="color:#B55E05">Tutor Applications</span></b></td>
      <td>"Become a Tutor" flow with credential uploads (grades, certificates), admin review, tutor profiles</td>
    </tr>
    <tr>
      <td><b><span style="color:#B55E05">Tutoring Requests</span></b></td>
      <td>Full CRUD for requests (subject, difficulty, modality, duration, budget in PHP, location, schedule); schedule-conflict checks</td>
    </tr>
    <tr>
      <td><b><span style="color:#B55E05">Tutor Directory</span></b></td>
      <td>Search and filter verified tutors by name or subject; ratings and transaction counts on each card</td>
    </tr>
    <tr>
      <td><b><span style="color:#B55E05">Transactions and Payments</span></b></td>
      <td>Lifecycle: Tutor accepted → Upfront paid → Ongoing → Closed and rated; upfront and balance payments (GCash or similar); both parties confirm Completed or Incomplete, with a reason required for incomplete</td>
    </tr>
    <tr>
      <td><b><span style="color:#B55E05">Messaging</span></b></td>
      <td>Pre-acceptance and transaction chat; history auto-expires after 7 days</td>
    </tr>
    <tr>
      <td><b><span style="color:#B55E05">Ratings and Feedback</span></b></td>
      <td>5-star rating and comment after completion; averages shown on tutor profiles</td>
    </tr>
    <tr>
      <td><b><span style="color:#B55E05">Admin and Moderation</span></b></td>
      <td>Role-based dashboard, user management, verification review, support tickets and complaints, dismiss or ban accounts</td>
    </tr>
    <tr>
      <td><b><span style="color:#B55E05">Access Control</span></b></td>
      <td>Role-based authorization (Student, Tutor, Admin) with a dedicated "No Access" page</td>
    </tr>
  </tbody>
</table>

<h2><u><b><i><span style="color:#0B5494">Tech Stack</span></i></b></u></h2>

<table>
  <thead>
    <tr>
      <th align="center" style="background-color:#CFE2F3">Layer</th>
      <th align="center" style="background-color:#CFE2F3">Technology</th>
    </tr>
  </thead>
  <tbody>
    <tr>
      <td><b>Language / Framework</b></td>
      <td><span style="color:#B55E05">C#, ASP.NET Core MVC (Razor views, Tag Helpers)</span></td>
    </tr>
    <tr>
      <td><b>Authentication</b></td>
      <td><span style="color:#B55E05">ASP.NET Core Identity</span></td>
    </tr>
    <tr>
      <td><b>ORM</b></td>
      <td><span style="color:#B55E05">Entity Framework Core (Code-First migrations)</span></td>
    </tr>
    <tr>
      <td><b>Database</b></td>
      <td><span style="color:#B55E05">Microsoft SQL Server</span></td>
    </tr>
    <tr>
      <td><b>Verification</b></td>
      <td><span style="color:#B55E05">GMail SMTP</span></td>
    </tr>
    <tr>
      <td><b>Version control</b></td>
      <td><span style="color:#B55E05">Git and GitHub</span></td>
    </tr>
    <tr>
      <td><b>Hosting</b></td>
      <td><span style="color:#B55E05">Azure for Students VM</span></td>
    </tr>
  </tbody>
</table>

<h2><u><b><i><span style="color:#0B5494">Architecture</span></i></b></u></h2>

PALearn follows the **Model-View-Controller** pattern, with business logic kept in a separate service layer so controllers stay lightweight.

<table>
  <thead>
    <tr>
      <th align="center" style="background-color:#CFE2F3">Layer</th>
      <th align="center" style="background-color:#CFE2F3">Examples</th>
    </tr>
  </thead>
  <tbody>
    <tr>
      <td><b>Models / ViewModels</b></td>
      <td><code style="color:#178038">TutoringRequest</code>, <code style="color:#178038">RegisterViewModel</code>, <code style="color:#178038">LoginViewModel</code>, <code style="color:#178038">RequestFormViewModel</code>, <code style="color:#178038">RequestDetailsViewModel</code> (validated with Data Annotations and <code style="color:#178038">IValidatableObject</code>)</td>
    </tr>
    <tr>
      <td><b>Views</b></td>
      <td><code style="color:#178038">Register.cshtml</code>, <code style="color:#178038">Login.cshtml</code>, <code style="color:#178038">Create.cshtml</code>, <code style="color:#178038">Edit.cshtml</code>, shared <code style="color:#178038">_RequestFields.cshtml</code> partial</td>
    </tr>
    <tr>
      <td><b>Controllers</b></td>
      <td><code style="color:#178038">AccountController</code>, <code style="color:#178038">TutoringRequestsController</code>, <code style="color:#178038">BecomeTutorController</code>, <code style="color:#178038">ChatController</code>, <code style="color:#178038">AdminDashboardController</code>, <code style="color:#178038">AdminTicketsController</code>, <code style="color:#178038">BrowseRequestsController</code></td>
    </tr>
    <tr>
      <td><b>Services</b></td>
      <td><code style="color:#178038">AccountTypeResolver</code>, <code style="color:#178038">VerificationService</code>, <code style="color:#178038">TutoringRequestService</code>, <code style="color:#178038">TutorApplicantService</code>, <code style="color:#178038">ScheduleConflictService</code></td>
    </tr>
    <tr>
      <td><b>Infrastructure</b></td>
      <td><code style="color:#178038">FileValidators</code>, <code style="color:#178038">RequestRules</code>, <code style="color:#178038">ScheduleConflicts</code>, <code style="color:#178038">Avatars</code></td>
    </tr>
  </tbody>
</table>

All POST actions are protected with <code style="color:#178038">[ValidateAntiForgeryToken]</code>, and role-restricted controllers use <code style="color:#178038">[Authorize]</code>.

<h2><u><b><i><span style="color:#0B5494">OOP and SOLID in the Codebase</span></i></b></u></h2>

<b><span style="color:#B55E05">OOP pillars</span></b>

- **Encapsulation:** private fields and constants in <code style="color:#178038">FileExtensionValidator</code> and <code style="color:#178038">FileSizeValidator</code>; private helpers in several controllers.
- **Inheritance:** controllers inherit from <code style="color:#178038">Controller</code>.
- **Polymorphism:** <code style="color:#178038">IFileValidator</code> implementations; <code style="color:#178038">IValidatableObject</code> on <code style="color:#178038">RegisterViewModel</code> and <code style="color:#178038">RequestFormViewModel</code>.
- **Abstraction:** <code style="color:#178038">IFileValidator</code>, <code style="color:#178038">IScheduleConflictService</code>, <code style="color:#178038">ITutorApplicantService</code>.

<b><span style="color:#B55E05">SOLID</span></b>

- **SRP:** <code style="color:#178038">RequestRules</code> (edit/delete rules) and <code style="color:#178038">ScheduleConflictService</code> (conflict detection).
- **OCP / LSP:** new file validators can be added through <code style="color:#178038">IFileValidator</code> and substituted freely.
- **DIP:** <code style="color:#178038">AccountController</code> and <code style="color:#178038">TutoringRequestsController</code> receive interfaces through constructor injection. This is not yet consistent across the project: some controllers and services depend directly on <code style="color:#178038">ApplicationDbContext</code>.

<h2><u><b><i><span style="color:#0B5494">Getting Started</span></i></b></u></h2>

There are two ways to access PALearn:

1. Through the deployed website .
2. By running the application locally on your computer.

### **Option 1: Access Through the Live Website (Recommended)**

- No installation or code configuration is required. Simply follow the steps below to explore PALearn.

<b><span style="color:#B55E05">Step 1</span></b>**.** ***Visit PALearn***

- Click the link below to access the deployed application: https://palearn-eec0c9a4bqc6czfj.eastasia-01.azurewebsites.net/
- **Click here to access PALearn:**

<b><span style="color:#B55E05">Step 2</span></b>**.** ***Create an Account***

- Sign up using a working and valid Gmail account.
- Prepare your Certificate of Registration (COR) beforehand, as it is required for student verification.
- Provide the necessary information during registration.

<b><span style="color:#B55E05">Step 3</span></b>**.** ***Verify Your Email***

- Check your Gmail inbox for the verification message.
- Follow the instructions provided to confirm and activate your account.
- Make sure to check your spam or junk folder if the email does not appear in your inbox.

<b><span style="color:#B55E05">Step 4</span></b>**.** ***Explore the Navigation Bar***

Once logged in, familiarize yourself with the platform's navigation features:

<table>
  <thead>
    <tr>
      <th align="center" style="background-color:#CFE2F3">Navigation</th>
      <th align="center" style="background-color:#CFE2F3">Description</th>
    </tr>
  </thead>
  <tbody>
    <tr>
      <td><b>Dashboard</b></td>
      <td>Your personal dashboard, where you can view your profile and account information.</td>
    </tr>
    <tr>
      <td><b>Find Verified Tutors</b></td>
      <td>Browse verified tutors based on your subject requirements, budget, and preferred learning modality.</td>
    </tr>
    <tr>
      <td><b>Sessions</b></td>
      <td>View your tutoring sessions and transaction records.</td>
    </tr>
    <tr>
      <td><b>Chats</b></td>
      <td>Access your conversations with other users. Chat history automatically expires after seven days.</td>
    </tr>
    <tr>
      <td><b>Support</b></td>
      <td>Submit concerns or requests for assistance directly to the administrator.</td>
    </tr>
    <tr>
      <td><b>Notifications</b></td>
      <td>Receive updates and important notifications about your activities and transactions.</td>
    </tr>
    <tr>
      <td><b>Profile</b></td>
      <td>View and manage your personal profile. This section is also accessible through your Dashboard.</td>
    </tr>
  </tbody>
</table>

<b><span style="color:#B55E05">Step 5</span></b>**.** ***If You Are a Student (Looking for a Tutor)***

1. Create a tutoring request by providing the necessary details, including the subject, budget, preferred schedule, duration, and learning modality.
2. Submit your request and wait for verified tutors to apply.
3. Check your notifications when tutors apply to your request.
4. Communicate with interested tutors through the chat feature to discuss and finalize the arrangements.
5. Once both parties agree, proceed with the required upfront payment.
6. Begin your tutoring session.
7. After the session, settle the remaining balance and mark the session accordingly.
8. Submit a rating and feedback for your tutor. Your review will contribute to the tutor's displayed profile rating.

<b><span style="color:#B55E05">Step 6</span></b>**.** ***If You Are a Tutor (Providing Academic Assistance)***

1. Navigate to the available tutoring requests.
2. Browse student requests based on your subjects, availability, and expertise.
3. Apply to a request that matches your qualifications and availability.
4. Wait for the student to review your application and respond.
5. Once accepted, communicate with the student through the chat feature to finalize the tutoring arrangements.
6. Proceed with the agreed tutoring session and follow the platform's payment and session-completion process.
7. Once the session is completed, the student may provide a rating and feedback on your tutoring service.

<b><span style="color:#B55E05">Step 7</span></b>**.** ***Need Assistance?***

If you encounter any issues, have concerns, or need help navigating the platform, visit the **Support** section in the navigation bar to submit a request to the administrator.

### **Option 2: Run PALearn Locally (Localhost)**

For developers or users who want to explore the source code and run PALearn on their own machines, follow these instructions.

**Prerequisites**

- Visual Studio 2022 with the ASP.NET and web development workload
- .NET SDK matching the project's target framework (check the <code style="color:#178038">.csproj</code> file)
- Microsoft SQL Server (LocalDB or a full SQL Server instance)

**Installation and Setup**

<b><span style="color:#B55E05">Step 1</span></b>**.** ***Clone the Repository***

Open a terminal or command prompt and execute:

<pre><code style="color:#178038">git clone https://github.com/Kharl-png/PALearn.git
cd PALearn</code></pre>

<b><span style="color:#B55E05">Step 2</span></b>**.** ***Open the Solution***

Open the PALearn solution file (<code style="color:#178038">.sln</code>) in Visual Studio 2022.

<b><span style="color:#B55E05">Step 3</span></b>**.** ***Configure the Database***

Update the <code style="color:#178038">DefaultConnection</code> connection string in <code style="color:#178038">appsettings.json</code> to match your local SQL Server instance.

<b><span style="color:#B55E05">Step 4</span></b>**.** ***Apply Database Migrations***

Open the **Package Manager Console** in Visual Studio and execute:

<pre><code style="color:#178038">Update-Database</code></pre>

<b><span style="color:#B55E05">Step 5</span></b>**.** ***Run the Application***

Select **Kestrel or IIS Express** as the launch profile and press <code style="color:#178038">F5</code> to build and run PALearn.

Once the application starts, access it through the localhost URL displayed by Visual Studio or your browser.

<b><span style="color:#B55E05">Step 6</span></b>**.** ***Create an Account***

Register using a working Gmail account and prepare your Certificate of Registration (COR) for student verification. Complete the email verification process before accessing the platform's features.

<b><span style="color:#B55E05">Step 7</span></b>**.** ***Explore PALearn***

Follow the same user instructions provided in **Option 1: Access Through the Live Website**, including the navigation features, student and tutor workflows, and support process.

<h2><u><b><i><span style="color:#0B5494">Future Improvements</span></i></b></u></h2>

1. <b><span style="color:#B55E05">Tutor-assigned tasks:</span></b> Google Classroom-style assignments with deadlines.
2. <b><span style="color:#B55E05">User streaks:</span></b> rewards for consistent tutoring participation.
3. <b><span style="color:#B55E05">Progress tracking:</span></b> summaries of completed tasks, sessions, and tutor feedback.
