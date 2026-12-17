using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace BookLibrary
{
    public class UserAccount
    {
        public string email { get; set; } = "";
        public string password { get; set; } = "";
    }

    public class UserFile
    {
        public List<UserAccount> users { get; set; } = new List<UserAccount>();
    }

    public class AuthenticationLogic
    {
        public string ValidateLogin(string username, string password)
        {
            if (!username.EndsWith("@gmail.com", StringComparison.OrdinalIgnoreCase))
            {
                return "INVALID_GMAIL";
            }

            string filePath = Path.Combine(AppContext.BaseDirectory, "users.json");  

            if (!File.Exists(filePath))
            {
                return "FILE_NOT_FOUND";
            }

            string json = File.ReadAllText(filePath);

            UserFile? data = JsonSerializer.Deserialize<UserFile>(json);

            if (data == null || data.users == null)
            {
                return "FILE_INVALID";
            }

            UserAccount? account = data.users.FirstOrDefault(
                user => string.Equals(user.email, username, StringComparison.OrdinalIgnoreCase)
            );

            if (account == null)
            {
                return "USER_NOT_FOUND";
            }

            if (account.password != password)
            {
                return "WRONG_PASSWORD";
            }

            return "SUCCESS";
        }
        public string RegisterUser(string email, string password)
        {
            if (!email.EndsWith("@gmail.com", StringComparison.OrdinalIgnoreCase))
                return "INVALID_GMAIL";

            if (string.IsNullOrWhiteSpace(password))
                return "EMPTY_PASSWORD";

            string filePath = Path.Combine(AppContext.BaseDirectory, "users.json");

            UserFile data = new UserFile();

            if (File.Exists(filePath))
            {
                string json = File.ReadAllText(filePath);
                data = JsonSerializer.Deserialize<UserFile>(json) ?? new UserFile();
            }

            if (data.users.Any(u => string.Equals(u.email, email, StringComparison.OrdinalIgnoreCase)))
                return "ALREADY_EXISTS";

            data.users.Add(new UserAccount { email = email, password = password });

            string newJson = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filePath, newJson);

            return "SUCCESS";
        }
    }
}