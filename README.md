# Bicycle and Mushroom App

| Course information | Details |
| --- | --- |
| Course | INSY 8411 Dot Net |
| Assignment | Lab 2 |
| Class group | D |
| Student | Manzi Delphin (26021) |
| Institution | Adventist University of Central Africa (AUCA) |

## About the App

This is a C# Windows Forms desktop app. You first create an account and sign in. The app then opens an options menu where you can choose the Bicycle Rental Calculator or the Mushroom Identification Form.

## Main Parts of the App

| Screen | What it does |
| --- | --- |
| Registration | Creates a new account using your full name, username, and password. You enter the password twice to confirm it. |
| Login | Checks your username and password and opens the options menu when they are correct. |
| Options | Lets you choose which feature to open or sign out. |
| Bicycle Rental Calculator | Uses the rental details you enter to calculate and display the total cost. |
| Mushroom Identification | Displays the mushroom name in a message box. |
| Logout | Ends your session and returns you to the login screen. |

## What You Need

- A Windows computer
- Visual Studio with the **.NET desktop development** workload
- SQL Server Express
- SQL Server Management Studio (SSMS) to set up and check the database

## How to Set Up and Run the App

1. Download or clone this repository.
2. Open the `.sln` file in Visual Studio.
3. Open SSMS and connect to your SQL Server Express instance.
4. Set up the `BicycleMushroomDB` database and its `dbo.Users` table. The table must match the columns used by the registration and login code.
5. Check the app's connection string. It tells the app which SQL Server instance and database to use. Update the server name if it differs on your computer.
6. In Visual Studio, press **F5** to start the app.

## What to Try First

1. Choose **Create Account** on the login screen.
2. Enter a name, a new username, and a test password. Confirm the password and register.
3. Return to the login screen and sign in with the account you just created.
4. Open **Bicycle Rental**, enter sample rental details, and check that the total appears.
5. Try **Mushroom Identification** and check that the name appears in a message box.
6. Select **Logout** and confirm that the app returns to the login screen.

## How the Database Works

When you register, the app saves your account in SQL Server. It stores a scrambled version of your password called a **hash**. When you sign in, the app checks your password against the saved hash.

If registration or login fails with a database error, check that SQL Server Express is running, that the connection string points to the correct instance, and that `BicycleMushroomDB` contains the `dbo.Users` table.
