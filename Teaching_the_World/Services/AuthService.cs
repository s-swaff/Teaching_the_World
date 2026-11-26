using Microsoft.Data.SqlClient;

namespace Teaching_the_World.Views.Services
{
    // Отдельный класс — доступен везде, где подключён namespace
    public class StudentInfo
    {
        public int UserID;
        public string DisplayName;
        public string Login;
    }

    public class AuthService
    {
        private readonly string _connStr =
            @"Server=(localdb)\MSSQLLocalDB;Database=EduPrep;Trusted_Connection=True;Encrypt=False;";

        // ─────────────────────────────────────────────
        //  Авторизация
        // ─────────────────────────────────────────────

        public (bool Success, int UserID, string Role, string DisplayName) Authenticate(string login, string password)
        {
            using (var conn = new SqlConnection(_connStr))
            {
                conn.Open();

                string sql = "SELECT UserID, Role, DisplayName FROM Users WHERE Login=@login AND PasswordHash=@pwd";

                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@login", login);
                    cmd.Parameters.AddWithValue("@pwd", password);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            int id = (int)reader["UserID"];
                            string role = reader["Role"].ToString();
                            string name = reader["DisplayName"].ToString();
                            return (true, id, role, name);
                        }
                    }
                }
            }
            return (false, 0, null, null);
        }

        // ─────────────────────────────────────────────
        //  Прогресс
        // ─────────────────────────────────────────────

        public System.Collections.Generic.HashSet<int> GetCompletedLessons(int userId, string subject)
        {
            var result = new System.Collections.Generic.HashSet<int>();

            using (var conn = new SqlConnection(_connStr))
            {
                conn.Open();
                string sql = "SELECT LessonNumber FROM Progress WHERE UserID=@uid AND Subject=@sub";

                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@uid", userId);
                    cmd.Parameters.AddWithValue("@sub", subject);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                            result.Add((int)reader["LessonNumber"]);
                    }
                }
            }
            return result;
        }

        public void MarkLessonCompleted(int userId, string subject, int lessonNumber)
        {
            using (var conn = new SqlConnection(_connStr))
            {
                conn.Open();

                string sql = @"
                    IF NOT EXISTS (SELECT 1 FROM Progress WHERE UserID=@uid AND Subject=@sub AND LessonNumber=@num)
                        INSERT INTO Progress (UserID, Subject, LessonNumber) VALUES (@uid, @sub, @num)";

                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@uid", userId);
                    cmd.Parameters.AddWithValue("@sub", subject);
                    cmd.Parameters.AddWithValue("@num", lessonNumber);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public int GetTotalCompletedLessons(int userId)
        {
            using (var conn = new SqlConnection(_connStr))
            {
                conn.Open();
                string sql = "SELECT COUNT(*) FROM Progress WHERE UserID=@uid AND LessonNumber < 100";

                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@uid", userId);
                    return (int)cmd.ExecuteScalar();
                }
            }
        }

        // ─────────────────────────────────────────────
        //  Профиль
        // ─────────────────────────────────────────────

        public class UserProfile
        {
            public string DisplayName;
            public string Phone;
            public string Email;
            public string AvatarPath;
        }

        public UserProfile GetProfile(int userId)
        {
            using (var conn = new SqlConnection(_connStr))
            {
                conn.Open();
                string sql = "SELECT DisplayName, Phone, Email, AvatarPath FROM Users WHERE UserID=@uid";

                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@uid", userId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new UserProfile
                            {
                                DisplayName = reader["DisplayName"]?.ToString() ?? "",
                                Phone = reader["Phone"] == System.DBNull.Value ? "" : reader["Phone"].ToString(),
                                Email = reader["Email"] == System.DBNull.Value ? "" : reader["Email"].ToString(),
                                AvatarPath = reader["AvatarPath"] == System.DBNull.Value ? null : reader["AvatarPath"].ToString()
                            };
                        }
                    }
                }
            }
            return null;
        }

        public void UpdateProfile(int userId, string displayName, string phone, string email, string avatarPath)
        {
            using (var conn = new SqlConnection(_connStr))
            {
                conn.Open();
                string sql = @"UPDATE Users SET DisplayName=@name, Phone=@phone, Email=@email, AvatarPath=@avatar
                               WHERE UserID=@uid";

                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@name", displayName ?? "");
                    cmd.Parameters.AddWithValue("@phone", string.IsNullOrWhiteSpace(phone) ? (object)System.DBNull.Value : phone);
                    cmd.Parameters.AddWithValue("@email", string.IsNullOrWhiteSpace(email) ? (object)System.DBNull.Value : email);
                    cmd.Parameters.AddWithValue("@avatar", string.IsNullOrWhiteSpace(avatarPath) ? (object)System.DBNull.Value : avatarPath);
                    cmd.Parameters.AddWithValue("@uid", userId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // ─────────────────────────────────────────────
        //  Смена пароля
        // ─────────────────────────────────────────────

        public bool ChangePassword(int userId, string oldPassword, string newPassword)
        {
            using (var conn = new SqlConnection(_connStr))
            {
                conn.Open();

                string checkSql = "SELECT COUNT(*) FROM Users WHERE UserID=@uid AND PasswordHash=@old";

                using (var checkCmd = new SqlCommand(checkSql, conn))
                {
                    checkCmd.Parameters.AddWithValue("@uid", userId);
                    checkCmd.Parameters.AddWithValue("@old", oldPassword);

                    int count = (int)checkCmd.ExecuteScalar();
                    if (count == 0)
                        return false;
                }

                string updateSql = "UPDATE Users SET PasswordHash=@new WHERE UserID=@uid";

                using (var cmd = new SqlCommand(updateSql, conn))
                {
                    cmd.Parameters.AddWithValue("@new", newPassword);
                    cmd.Parameters.AddWithValue("@uid", userId);
                    cmd.ExecuteNonQuery();
                }

                return true;
            }
        }

        // ─────────────────────────────────────────────
        //  Для учителя
        // ─────────────────────────────────────────────

        public System.Collections.Generic.List<StudentInfo> GetAllStudents()
        {
            var list = new System.Collections.Generic.List<StudentInfo>();

            using (var conn = new SqlConnection(_connStr))
            {
                conn.Open();
                string sql = "SELECT UserID, DisplayName, Login FROM Users WHERE Role='Student' ORDER BY DisplayName";

                using (var cmd = new SqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new StudentInfo
                        {
                            UserID = (int)reader["UserID"],
                            DisplayName = reader["DisplayName"].ToString(),
                            Login = reader["Login"].ToString()
                        });
                    }
                }
            }
            return list;
        }
    }
}