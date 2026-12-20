Habit Logger
Habit Logger - C# application, using Visual Studio code.

Console based CRUD application to track water drinking habit. Developed using C# and SQLite.

Given Requirements:
 When the application starts, it should create a sqlite database, if one isn’t present.
 It should also create a table in the database, where the habit will be logged.
 You need to be able to insert, delete, update and view your habit.
 You should handle all possible errors so that the application never crashes
 The application should only be terminated when the user inserts 0
 
SQLite database connection

The program uses a SQLite db connection to store and read information.
If no database exists, or the correct table does not exist they will be created on program start.
A console based UI where users can navigate by key presses

image
CRUD DB functions

From the main menu users can Create, Read, Update or Delete entries for whichever date they want, entered in mm-DD-yyyy format. Duplicate days will not be inputted.
Time and Dates inputted are checked to make sure they are in the correct and realistic format.
Basic Reports of Cumulative hours

