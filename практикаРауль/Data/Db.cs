using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.Data.Sqlite;

namespace практикаРауль.Data
{
    public record FriendRecord(string Id, string LastName, string FirstName,
                              string? PhotoPath, int Points,
                              IReadOnlyList<string> Articles);

    public static class Db
    {
        private static string Folder =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "FriendDossier");

        private static string DbPath => Path.Combine(Folder, "friends.db");

        private static SqliteConnection Open()
        {
            Directory.CreateDirectory(Folder);
            var con = new SqliteConnection($"Data Source={DbPath}");
            con.Open();
            using var cmd = con.CreateCommand();
            cmd.CommandText = @"
CREATE TABLE IF NOT EXISTS Friends(
    Id         TEXT PRIMARY KEY,
    LastName   TEXT NOT NULL,
    FirstName  TEXT NOT NULL,
    PhotoPath  TEXT,
    Points     INTEGER NOT NULL,
    Articles   TEXT NOT NULL
);";
            cmd.ExecuteNonQuery();
            return con;
        }

        public static string SaveFriend(string lastName, string firstName, string? photoPath,
                                        IEnumerable<Crimes.Crime> crimes)
        {
            string id;
            do
            {
                id = "FR-" + DateTime.Now.ToString("yyMMddHHmmss") + "-" +
                     Guid.NewGuid().ToString("N")[..4].ToUpperInvariant();
            } while (Exists(id));

            var points = crimes.Sum(c => c.Points);
            var articles = string.Join("; ", crimes.Select(c => c.Article));

            using var con = Open();
            using var cmd = con.CreateCommand();
            cmd.CommandText = "INSERT INTO Friends(Id, LastName, FirstName, PhotoPath, Points, Articles) VALUES($id,$ln,$fn,$ph,$pt,$ar)";
            cmd.Parameters.AddWithValue("$id", id);
            cmd.Parameters.AddWithValue("$ln", lastName.Trim());
            cmd.Parameters.AddWithValue("$fn", firstName.Trim());
            cmd.Parameters.AddWithValue("$ph", (object?)photoPath ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$pt", points);
            cmd.Parameters.AddWithValue("$ar", articles);
            cmd.ExecuteNonQuery();
            return id;
        }

        private static bool Exists(string id)
        {
            using var con = Open();
            using var cmd = con.CreateCommand();
            cmd.CommandText = "SELECT COUNT(1) FROM Friends WHERE Id=$id";
            cmd.Parameters.AddWithValue("$id", id);
            return Convert.ToInt64(cmd.ExecuteScalar()) > 0;
        }

        public static List<FriendRecord> GetFriendsRanked()
        {
            using var con = Open();
            using var cmd = con.CreateCommand();
            cmd.CommandText = "SELECT Id, LastName, FirstName, PhotoPath, Points, Articles FROM Friends ORDER BY Points DESC, Id ASC";
            var list = new List<FriendRecord>();
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new FriendRecord(
                    r.GetString(0), r.GetString(1), r.GetString(2),
                    r.IsDBNull(3) ? null : r.GetString(3),
                    r.GetInt32(4),
                    r.GetString(5).Split(";", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)));
            }
            return list;
        }

        public static int GetRank(string id)
        {
            var friends = GetFriendsRanked();
            var idx = friends.FindIndex(f => f.Id == id);
            return idx < 0 ? friends.Count : idx + 1;
        }

        public static void SeedDemoIfNeeded()
        {
            if (GetFriendsRanked().Count > 0) return;

            var demo = new (string ln, string fn, int[] crimeIdx)[]
            {
                ("Трамп",    "Дональд", new[] { 0, 2, 5 }),
                ("Джонсон",  "Борис",   new[] { 1, 4, 9 }),
                ("Макрон",   "Эммануэль", new[] { 3, 7, 10 }),
                ("Кутц",     "Юрген",   new[] { 6, 8 }),
                ("Гавелеа",  "Микки",   new[] { 2, 11 }),
            };
            foreach (var (ln, fn, idxs) in demo)
                SaveFriend(ln, fn, null, idxs.Select(i => Crimes.List[i]));
        }
    }
}