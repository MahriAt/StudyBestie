using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudyBestie
{
    internal static class CurrentUser
    {
        public static int UserId { get; set; }
        public static string UserName { get; set; }
        public static string UserEmail { get; set; }
        public static DateTime Birthday { get; set; }
        public static string ImagePath { get; set; }

        public static void SetUser (User user)
        {
            UserId = user.Id;
            UserName = user.Name;
            UserEmail = user.Email;
            Birthday = user.Birthday;
            ImagePath = user.ImagePath;
        }

        public static void Clear()
        {
            UserId = 0;
            UserName = "";
            UserEmail = "";
            Birthday = DateTime.MinValue;
        }
    }
}
