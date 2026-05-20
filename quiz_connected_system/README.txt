QUIZLINK CONNECTED WEB + DESKTOP SYSTEM

Included:
1. PHP/MySQL Web App
2. Visual Studio 2022 Windows Forms Desktop App
3. Shared MySQL database with preloaded Math, Filipino, and Science questions
4. Easy, Medium, Hard difficulty
5. 20, 30, or 50 item quiz selection
6. Shuffled questions and shuffled choices
7. Shared results table showing whether quiz was taken from Web or Desktop

DEFAULT ACCOUNTS
Admin Web Login:
Email: admin@gmail.com
Password: admin123

Student Login for Web/Desktop:
Email: student@gmail.com
Password: student123

WEB APP SETUP
1. Open XAMPP and start Apache and MySQL.
2. Open phpMyAdmin.
3. Import database.sql.
4. Copy the web folder to htdocs and rename it quizlink_web.
5. Open http://localhost/quizlink_web

DESKTOP APP SETUP IN VISUAL STUDIO 2022
1. Install Visual Studio 2022 with .NET Desktop Development workload.
2. Open desktop/QuizDesktopApp.sln.
3. Right-click the project, choose Restore NuGet Packages.
4. Make sure MySQL/XAMPP is running and database.sql is already imported.
5. Run the project.

DATABASE CONNECTION
Web connection file:
web/config/db.php

Desktop connection string:
desktop/QuizDesktopApp/Program.cs

Default MySQL settings are:
host: localhost
user: root
password: blank
database: quiz_connected_db

HOW THEY CONNECT
Both systems connect to the same MySQL database. When admin adds/manages quizzes in the web app, the desktop app can use those records. When students answer in the desktop app, results are saved in the same results table and visible in web admin results.
