using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace StudyBestie
{
    internal class DataBaseManager
    {
        string cs = @"Data Source=studybestie.db;Version=3;";

        public void CreateDatabaseAndTable()
        {
            if(!File.Exists("studybestie.db"))
              SQLiteConnection.CreateFile("studybestie.db");
            
            using (var conn = new System.Data.SQLite.SQLiteConnection(cs))
            {
                try
                {
                    conn.Open();
                    string sqlFK = "PRAGMA foreign_keys = ON;";
                    using (SQLiteCommand command = new SQLiteCommand(sqlFK, conn))
                    {
                        command.ExecuteNonQuery();
                    }
                    string sqlUsers = @"CREATE TABLE IF NOT EXISTS Users (
                                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                                    Name TEXT,
                                    Email TEXT,
                                    Birthday DATE,
                                    Password TEXT,
                                    ImagePath TEXT)";

                    string sqlColors = @"CREATE TABLE IF NOT EXISTS Colors (
                                    Id INTEGER PRIMARY KEY AUTOINCREMENT, 
                                    ColorName TEXT,
                                    ColorCode INTEGER)";
                    string sqlCategories = @"CREATE TABLE IF NOT EXISTS Categories (
                                    Id INTEGER PRIMARY KEY AUTOINCREMENT, 
                                    CategoryColor INTEGER,
                                    CategoryName TEXT,
                                    UserId INTEGER,
                                    FOREIGN KEY(CategoryColor) REFERENCES Colors(Id),
                                    FOREIGN KEY(UserId) REFERENCES Users(Id))";
                    string sqlTimers = @"CREATE TABLE IF NOT EXISTS Timers (
                                    Id INTEGER PRIMARY KEY AUTOINCREMENT, 
                                    TimerTime INTEGER,
                                    Category INTEGER,
                                    TimerDate DATE,
                                    UserId INTEGER,
                                    FOREIGN KEY(Category) REFERENCES Categories(Id),
                                    FOREIGN KEY(UserId) REFERENCES Users(Id))";
                    string sqlNotes = @"CREATE TABLE IF NOT EXISTS Notes (
                                    Id INTEGER PRIMARY KEY AUTOINCREMENT, 
                                    NoteTitle TEXT,
                                    NoteContent TEXT,
                                    NoteDate DATE,
                                    UserId INTEGER,
                                    FOREIGN KEY(UserId) REFERENCES Users(Id))";
                    using (SQLiteCommand command = new SQLiteCommand(sqlUsers, conn))
                    {
                        command.ExecuteNonQuery();
                    }
                    using (SQLiteCommand command = new SQLiteCommand(sqlColors, conn))
                    {
                        command.ExecuteNonQuery();
                    }
                    using (SQLiteCommand command = new SQLiteCommand(sqlCategories, conn))
                    {
                        command.ExecuteNonQuery();
                    }
                    using (SQLiteCommand command = new SQLiteCommand(sqlTimers, conn))
                    {
                        command.ExecuteNonQuery();
                    }
                    using (SQLiteCommand command = new SQLiteCommand(sqlNotes, conn))
                    {
                        command.ExecuteNonQuery();
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error creating database or tables: {ex.Message}");
                }
            }
        }

        public int InsertColor(int colorCode)
        {
            int colorId = -1;
            using (var conn = new System.Data.SQLite.SQLiteConnection(cs))
            {
                try
                {
                    conn.Open();
                    string sql = "INSERT INTO Colors (ColorCode) VALUES (@ColorCode)";
                    using (var cmd = new System.Data.SQLite.SQLiteCommand(sql, conn))
                    {
                        
                        cmd.Parameters.AddWithValue("@ColorCode", colorCode);
                        cmd.ExecuteNonQuery();
                    }
                    string getIdSql = "SELECT last_insert_rowid()";
                    using (var getIdCmd = new System.Data.SQLite.SQLiteCommand(getIdSql, conn))
                    {
                        colorId = Convert.ToInt32(getIdCmd.ExecuteScalar());
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error inserting color: {ex.Message}");
                }
            }
            return colorId;
        }

        public void InsertCategory(string categoryName, int categoryColor)
        {
            using (var conn = new System.Data.SQLite.SQLiteConnection(cs))
            {
                try
                {
                    conn.Open();
                    string sql = "INSERT INTO Categories (CategoryName, CategoryColor, UserId) VALUES (@CategoryName, @CategoryColor, @UserId)";
                    using (var cmd = new System.Data.SQLite.SQLiteCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@CategoryName", categoryName);
                        cmd.Parameters.AddWithValue("@CategoryColor", categoryColor);
                        cmd.Parameters.AddWithValue("@UserId", CurrentUser.UserId);
                        cmd.ExecuteNonQuery();
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error inserting category: {ex.Message}");
                }
            }
        }
        public void InsertTimer(int timerTime, int category, DateTime timerDate)
        {
            using (var conn = new System.Data.SQLite.SQLiteConnection(cs))
            {
                conn.Open();
                string sql = "INSERT INTO Timers (TimerTime, Category, TimerDate, UserId) VALUES (@TimerTime, @Category, @TimerDate, @UserId)";
                using (var cmd = new System.Data.SQLite.SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@TimerTime", timerTime);
                    cmd.Parameters.AddWithValue("@Category", category);
                    cmd.Parameters.AddWithValue("@TimerDate", timerDate);
                    cmd.Parameters.AddWithValue("@UserId", CurrentUser.UserId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public DataTable GetColors()
        {
            DataTable colors = new DataTable();
            using (var conn = new System.Data.SQLite.SQLiteConnection(cs))
            {
                conn.Open();
                string sql = "SELECT Id, ColorName FROM Colors";
                using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(sql, conn))
                {
                    adapter.Fill(colors); // Fill the DataTable with data
                }

            }
            return colors;
        }

        //--------- For Statistics --------------//
        public DataTable GetCategories()
        {
            DataTable categories = new DataTable();
            using (var conn = new SQLiteConnection(cs))
            {
                conn.Open();
                string sql = "SELECT Id, CategoryName FROM Categories WHERE UserId = " + CurrentUser.UserId;
                using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(sql, conn))
                {
                    adapter.Fill(categories); // Fill the DataTable with data 
                }
            }
            return categories;
        }
        public DataTable GetTimerData()
        {
            DataTable timerDataTable = new DataTable();
            using (SQLiteConnection conn = new SQLiteConnection(cs))
            {
                try
                {
                    conn.Open();
                    //string sql = "SELECT * FROM Timers INNER JOIN Categories ON Timers.Category = Categories.Id INNER JOIN Colors ON Categories.CategoryColor = Colors.Id";
                    string sql = @"SELECT Timers.Id, Timers.TimerTime, Categories.CategoryName, Colors.ColorCode, Timers.TimerDate 
                               FROM Timers 
                               INNER JOIN Categories ON Timers.Category = Categories.Id 
                               INNER JOIN Colors ON Categories.CategoryColor = Colors.Id
                               WHERE UserId = " + CurrentUser.UserId;
                    // DataAdapter is a bridge between Database and DataSet (DataTable).
                    using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(sql, conn))
                    {

                        adapter.Fill(timerDataTable); // Fill the DataTable with data 
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error retrieving timer data: {ex.Message}");
                }
                return timerDataTable;
            }
        }
        public DataTable CalculateStatistics()
        {
            DataTable statisticsTable = new DataTable();
            using (SQLiteConnection conn = new SQLiteConnection(cs))
            {
                try
                {
                    conn.Open();
                    string sql = @"SELECT Categories.CategoryName, SUM(Timers.TimerTime) AS TotalTime, Colors.ColorCode
                                   FROM Timers
                                   INNER JOIN Categories ON Timers.Category = Categories.Id
                                   INNER JOIN Colors ON Categories.CategoryColor = Colors.Id
                                   WHERE Categories.UserId =" + CurrentUser.UserId + " GROUP BY Categories.CategoryName";
                                   
                    using(SQLiteDataAdapter adapter = new SQLiteDataAdapter(sql, conn))
                    {
                        adapter.Fill(statisticsTable);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error calculating statistics: {ex.Message}");
                }
                return statisticsTable;
            }
        }
        public int TotalHours()
        {
            int hours = 0;
            using(SQLiteConnection conn = new SQLiteConnection(cs))
            {
                try
                {
                    conn.Open();
                    string sql = "SELECT SUM(TimerTime) FROM Timers WHERE UserId = " + CurrentUser.UserId;
                    using(SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                    {
                        hours = Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
                catch(Exception ex)
                {
                    Console.WriteLine($"Error getting total Hours: {ex.Message}");
                }
            }
            return hours;
        }

        public Dictionary<string, double> GetWeeklyStudyHours()
        {
            Dictionary<string, double> weeklyData = new Dictionary<string, double>();

            DateTime today = DateTime.Today;

            DateTime monday = today.AddDays(
                -(((int)today.DayOfWeek + 6) % 7)
            );

            DateTime nextMonday = monday.AddDays(7);

            // Initialize all weekdays with 0 hours
            for (int i = 0; i < 7; i++)
            {
                string day = monday.AddDays(i).ToString("ddd");
                weeklyData.Add(day, 0);
            }

            using (SQLiteConnection conn = new SQLiteConnection(cs))
            {
                conn.Open();

                string sql = @"
            SELECT date(Timers.TimerDate) AS StudyDate,
                   SUM(Timers.TimerTime) / 60.0 AS TotalHours
            FROM Timers
            
            WHERE UserId = @UserId
              AND date(Timers.TimerDate) >= @StartDate
              AND date(Timers.TimerDate) < @EndDate
            GROUP BY date(Timers.TimerDate)";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@UserId", CurrentUser.UserId);
                    cmd.Parameters.AddWithValue("@StartDate", monday.ToString("yyyy-MM-dd"));
                    cmd.Parameters.AddWithValue("@EndDate", nextMonday.ToString("yyyy-MM-dd"));

                    using (SQLiteDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            DateTime date = Convert.ToDateTime(reader["StudyDate"]);
                            string day = date.ToString("ddd");

                            weeklyData[day] = Math.Round(
                                Convert.ToDouble(reader["TotalHours"]), 2);
                        }
                    }
                }
            }

            return weeklyData;
        }
        //------------- Notes -------------//
        public int InsertNote(string NoteTitle, string NoteText, DateTime NoteDate)
        {
            int id = -1;
            using (SQLiteConnection conn = new SQLiteConnection(cs))
            {
                try
                {
                    conn.Open();
                    string sql = "INSERT INTO Notes (NoteTitle, NoteContent, NoteDate, UserId) VALUES (@NoteTitle, @NoteContent, @NoteDate, @UserId)";
                    using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@NoteTitle", NoteTitle);
                        cmd.Parameters.AddWithValue("@NoteContent", NoteText);
                        cmd.Parameters.AddWithValue("@NoteDate", NoteDate);
                        cmd.Parameters.AddWithValue("@UserId", CurrentUser.UserId);
                        cmd.ExecuteNonQuery();
                    }
                    string getIdSql = "SELECT last_insert_rowid()";
                    using (var getIdCmd = new System.Data.SQLite.SQLiteCommand(getIdSql, conn))
                    {
                        id = Convert.ToInt32(getIdCmd.ExecuteScalar());
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error inserting note: {ex.Message}");
                }
            }
            return id;
        }

        public DataTable GetAllNotes()
        {
            DataTable notes = new DataTable();
            using(SQLiteConnection conn = new SQLiteConnection(cs))
            {
                try
                {
                    conn.Open();
                    string sql = "SELECT * FROM Notes  WHERE UserId = " + CurrentUser.UserId;
                    using(SQLiteDataAdapter adapter = new SQLiteDataAdapter(sql, conn))
                    {
                        adapter.Fill(notes);
                    }
                }
                catch(Exception ex)
                {
                    Console.WriteLine($"Error retrieving notes: {ex.Message}");
                }
                return notes;
            }
        }

        public void DeleteNote(int id)
        {
            using(SQLiteConnection conn = new SQLiteConnection(cs))
            {
                conn.Open();
                string sql = "DELETE FROM Notes WHERE Id = @id";
                using(SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
        public bool UpdateNote(int id, string NoteTitle, string NoteContent)
        {
            using (SQLiteConnection conn = new SQLiteConnection(cs))
            {
                try
                {
                    conn.Open();

                    string sql = @"UPDATE notes 
                           SET noteTitle = @title,
                               noteContent = @content
                           WHERE Id = @id";

                    using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@title", NoteTitle);
                        cmd.Parameters.AddWithValue("@content", NoteContent);
                        cmd.Parameters.AddWithValue("@id", id);

                        cmd.ExecuteNonQuery();
                    }
                    return true;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error updating note: {ex.Message}");
                    return false;
                }

            }
        }
        //--------- User --------------//
        public int InsertUser(string name, string email, DateTime birthday, string password, string imagePath)
        {
            int id = -1;
            using (SQLiteConnection conn = new SQLiteConnection(cs))
            {
                try
                {
                    conn.Open();
                    string sql = "INSERT INTO Users (Name, Email, Birthday, Password, ImagePath) VALUES (@UserName, @UserEmail, @UserBirthday, @UserPassword, @ImagePath)";
                    using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserName", name);
                        cmd.Parameters.AddWithValue("@UserEmail", email);
                        cmd.Parameters.AddWithValue("@UserBirthday", birthday);
                        cmd.Parameters.AddWithValue("@UserPassword", password);
                        cmd.Parameters.AddWithValue("@ImagePath", imagePath);
                        cmd.ExecuteNonQuery();
                    }
                    string getIdSql = "SELECT last_insert_rowid()";
                    using (var getIdCmd = new System.Data.SQLite.SQLiteCommand(getIdSql, conn))
                    {
                        id = Convert.ToInt32(getIdCmd.ExecuteScalar());
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error inserting user: {ex.Message}");
                }
            }
            return id;
        }

        public User LogInUser(string email, string password)
        {
            
            using(SQLiteConnection conn = new SQLiteConnection(cs))
            {
                try
                {
                    conn.Open();
                    string sql = "SELECT * FROM Users WHERE Email = @email AND Password = @password";
                    using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@email", email);
                        cmd.Parameters.AddWithValue("@password", password);
                        using (SQLiteDataReader reader = cmd.ExecuteReader()) 
                        {
                            if (reader.Read()) 
                            {
                                User user = new User
                                {
                                    Id = Convert.ToInt32(reader["Id"]),
                                    Name = reader["Name"].ToString(),
                                    Email = reader["Email"].ToString(),
                                    Birthday = Convert.ToDateTime(reader["Birthday"]),
                                    ImagePath = reader["ImagePath"].ToString()

                                };

                                return user;
                            }
                        
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error finding user:{ex.Message}");
                }
                return null;
            }
            
        }

        public  User UpdateUser ( string Name, string Email, DateTime Birthday)
        {
            using(SQLiteConnection conn = new SQLiteConnection(cs))
            {
                try
                {
                    conn.Open();
                    string sql = @"UPDATE Users SET Name = @UserName,
                                    Email = @UserEmail,
                                    Birthday = @UserBirthday
                                    WHERE Id = @Id";
                    using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserName", Name);
                        cmd.Parameters.AddWithValue("@UserEmail", Email);
                        cmd.Parameters.AddWithValue("UserBirthday", Birthday);
                        cmd.Parameters.AddWithValue("@Id", CurrentUser.UserId);

                        cmd.ExecuteNonQuery();
                    }
                    string sqlGetUpdatedUser = "SELECT * FROM Users WHERE Id = " + CurrentUser.UserId;
                    using (SQLiteCommand cmd = new SQLiteCommand(sqlGetUpdatedUser, conn))
                    {
                        using (SQLiteDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                User user = new User
                                {
                                    Id = Convert.ToInt32(reader["Id"]),
                                    Name = reader["Name"].ToString(),
                                    Email = reader["Email"].ToString(),
                                    Birthday = Convert.ToDateTime(reader["Birthday"])

                                };

                                return user;
                            }

                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error finding user:{ex.Message}");
                }
            }
            return null;
        }
    }
}
