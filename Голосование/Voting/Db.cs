using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Voting
{
    /// <summary>Работа с базой Access «Голосование».</summary>
    public static class Db
    {
        private static readonly string[] Providers =
        {
            "Microsoft.ACE.OLEDB.16.0",
            "Microsoft.ACE.OLEDB.12.0"
        };

        private static readonly string[] DbNames = { "Голосование.accdb", "Голосование.mdb" };

        private static string _connStr;
        public static string DbPath { get; private set; }

        // Таблицы
        private const string TUsers = "Пользователи";
        private const string TPolls = "Голосования";
        private const string TOptions = "ВариантыОтветов";
        private const string TVotes = "Голоса";

        // Поля (определяются по факту из базы, чтобы не зависеть от опечаток в названиях)
        private static string UId, ULogin, UPass, UName, UEmail, URole, UDate;
        private static string PId, PTitle, PDesc, PStart, PEnd, PActive;
        private static string OId, OPoll, OText;
        private static string VId, VUser, VPoll, VOption, VDate;

        private static string Q(string name)
        {
            return "[" + name + "]";
        }

        // ---------- Подключение ----------

        public static void Init()
        {
            DbPath = FindDb();
            if (DbPath == null) DbPath = AskDb();
            if (DbPath == null) throw new InvalidOperationException("Файл базы данных не выбран.");

            Exception last = null;
            foreach (string p in Providers)
            {
                string cs = "Provider=" + p + ";Data Source=" + DbPath + ";Persist Security Info=False;";
                try
                {
                    using (OleDbConnection c = new OleDbConnection(cs)) c.Open();
                    _connStr = cs;
                    last = null;
                    break;
                }
                catch (Exception ex)
                {
                    last = ex;
                }
            }
            if (_connStr == null)
            {
                throw new InvalidOperationException(
                    "Не удалось подключиться к базе Access:\n" + DbPath +
                    "\n\nПроверьте, что установлен 64-разрядный драйвер Microsoft Access Database Engine (ACE) " +
                    "и файл не открыт с ошибкой.\n\n" + (last != null ? last.Message : ""));
            }

            ResolveSchema();
            EnsureAdmin();
            EnsureUniqueVoteIndex();
        }

        private static string FindDb()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;

            string saved = Path.Combine(baseDir, "db_path.txt");
            try
            {
                if (File.Exists(saved))
                {
                    string p = File.ReadAllText(saved).Trim();
                    if (File.Exists(p)) return p;
                }
            }
            catch { }

            DirectoryInfo dir = new DirectoryInfo(baseDir);
            for (int i = 0; i < 7 && dir != null; i++)
            {
                foreach (string n in DbNames)
                {
                    string f = Path.Combine(dir.FullName, n);
                    if (File.Exists(f)) return f;
                }
                dir = dir.Parent;
            }
            return null;
        }

        private static string AskDb()
        {
            MessageBox.Show(
                "Не найден файл базы данных «Голосование.accdb».\nУкажите его вручную.",
                "Голосование", MessageBoxButtons.OK, MessageBoxIcon.Information);

            using (OpenFileDialog d = new OpenFileDialog())
            {
                d.Title = "Выберите базу данных Access";
                d.Filter = "Базы Access (*.accdb;*.mdb)|*.accdb;*.mdb|Все файлы (*.*)|*.*";
                if (d.ShowDialog() != DialogResult.OK) return null;
                try
                {
                    File.WriteAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "db_path.txt"), d.FileName);
                }
                catch { }
                return d.FileName;
            }
        }

        private static void ResolveSchema()
        {
            using (OleDbConnection c = Open())
            {
                List<string> u = Columns(c, TUsers);
                UId = Col(u, "КодПользов", TUsers, true);
                ULogin = Col(u, "Логин", TUsers, true);
                UPass = Col(u, "Пароль", TUsers, true);
                UName = Col(u, "Имя", TUsers, true);
                URole = Col(u, "Роль", TUsers, true);
                UEmail = Col(u, "Электрон", TUsers, false);
                UDate = Col(u, "ДатаРегист", TUsers, false);

                List<string> p = Columns(c, TPolls);
                PId = Col(p, "КодГолосов", TPolls, true);
                PTitle = Col(p, "Название", TPolls, true);
                PDesc = Col(p, "Описание", TPolls, true);
                PStart = Col(p, "ДатаСоздан", TPolls, true);
                PEnd = Col(p, "ДатаОконч", TPolls, true);
                PActive = Col(p, "Активно", TPolls, true);

                List<string> o = Columns(c, TOptions);
                OId = Col(o, "КодВариант", TOptions, true);
                OPoll = Col(o, "КодГолосов", TOptions, true);
                OText = Col(o, "ТекстВариа", TOptions, true);

                List<string> v = Columns(c, TVotes);
                VId = Col(v, "КодГолоса", TVotes, true);
                VUser = Col(v, "КодПользов", TVotes, true);
                VPoll = Col(v, "КодГолосов", TVotes, true);
                VOption = Col(v, "КодВариант", TVotes, true);
                VDate = Col(v, "ДатаГолос", TVotes, false);
            }
        }

        private static List<string> Columns(OleDbConnection c, string table)
        {
            List<string> list = new List<string>();
            DataTable dt = c.GetOleDbSchemaTable(OleDbSchemaGuid.Columns, new object[] { null, null, table, null });
            foreach (DataRow r in dt.Rows) list.Add(Convert.ToString(r["COLUMN_NAME"]));
            if (list.Count == 0)
                throw new InvalidOperationException("В базе нет таблицы «" + table + "».");
            return list;
        }

        private static string Col(List<string> cols, string prefix, string table, bool required)
        {
            string r = cols.FirstOrDefault(x => string.Equals(x, prefix, StringComparison.OrdinalIgnoreCase));
            if (r == null) r = cols.FirstOrDefault(x => x.StartsWith(prefix, StringComparison.OrdinalIgnoreCase));
            if (r == null && required)
                throw new InvalidOperationException("В таблице «" + table + "» нет поля «" + prefix + "…».");
            return r;
        }

        private static void EnsureAdmin()
        {
            if (!LoginExists("admin"))
                InsertUser("admin", "admin", "Администратор", null, "администратор");
        }

        private static void EnsureUniqueVoteIndex()
        {
            // Защита от повторного голосования на уровне БД. Если индекс уже есть — ошибка игнорируется.
            try
            {
                Exec("CREATE UNIQUE INDEX idx_vote_user_poll ON " + Q(TVotes) + " (" + Q(VUser) + ", " + Q(VPoll) + ")");
            }
            catch { }
        }

        // ---------- Низкий уровень ----------

        private static OleDbConnection Open()
        {
            OleDbConnection c = new OleDbConnection(_connStr);
            c.Open();
            return c;
        }

        private static OleDbParameter Param(object v)
        {
            OleDbParameter p = new OleDbParameter();
            if (v == null || v == DBNull.Value)
            {
                p.OleDbType = OleDbType.VarWChar;
                p.Value = DBNull.Value;
            }
            else if (v is DateTime)
            {
                p.OleDbType = OleDbType.Date;
                p.Value = (DateTime)v;
            }
            else if (v is bool)
            {
                p.OleDbType = OleDbType.Boolean;
                p.Value = (bool)v;
            }
            else if (v is int)
            {
                p.OleDbType = OleDbType.Integer;
                p.Value = (int)v;
            }
            else
            {
                string s = Convert.ToString(v);
                p.OleDbType = s.Length > 255 ? OleDbType.LongVarWChar : OleDbType.VarWChar;
                p.Value = s;
            }
            return p;
        }

        private static OleDbCommand Cmd(OleDbConnection c, string sql, object[] ps)
        {
            OleDbCommand cmd = new OleDbCommand(sql, c);
            foreach (object o in ps) cmd.Parameters.Add(Param(o));
            return cmd;
        }

        private static DataTable Query(string sql, params object[] ps)
        {
            using (OleDbConnection c = Open())
            using (OleDbCommand cmd = Cmd(c, sql, ps))
            using (OleDbDataAdapter a = new OleDbDataAdapter(cmd))
            {
                DataTable dt = new DataTable();
                a.Fill(dt);
                return dt;
            }
        }

        private static int Exec(string sql, params object[] ps)
        {
            using (OleDbConnection c = Open())
            using (OleDbCommand cmd = Cmd(c, sql, ps))
            {
                return cmd.ExecuteNonQuery();
            }
        }

        private static object Scalar(string sql, params object[] ps)
        {
            using (OleDbConnection c = Open())
            using (OleDbCommand cmd = Cmd(c, sql, ps))
            {
                return cmd.ExecuteScalar();
            }
        }

        private static int InsertGetId(string sql, params object[] ps)
        {
            using (OleDbConnection c = Open())
            {
                using (OleDbCommand cmd = Cmd(c, sql, ps)) cmd.ExecuteNonQuery();
                using (OleDbCommand idCmd = new OleDbCommand("SELECT @@IDENTITY", c))
                    return Convert.ToInt32(idCmd.ExecuteScalar());
            }
        }

        private static int I(object o)
        {
            return (o == null || o == DBNull.Value) ? 0 : Convert.ToInt32(o);
        }

        private static string S(object o)
        {
            return (o == null || o == DBNull.Value) ? "" : Convert.ToString(o);
        }

        private static DateTime? D(object o)
        {
            if (o == null || o == DBNull.Value) return null;
            return Convert.ToDateTime(o);
        }

        private static bool B(object o)
        {
            if (o == null || o == DBNull.Value) return false;
            return Convert.ToBoolean(o);
        }

        // ---------- Пользователи ----------

        public static bool LoginExists(string login)
        {
            object n = Scalar("SELECT COUNT(*) FROM " + Q(TUsers) + " WHERE " + Q(ULogin) + "=?", login);
            return I(n) > 0;
        }

        private static void InsertUser(string login, string pass, string name, string email, string role)
        {
            List<string> cols = new List<string> { ULogin, UPass, UName, URole };
            List<object> vals = new List<object> { login, pass, name, role };
            if (UEmail != null)
            {
                cols.Add(UEmail);
                vals.Add(string.IsNullOrWhiteSpace(email) ? null : email);
            }
            if (UDate != null)
            {
                cols.Add(UDate);
                vals.Add(DateTime.Now);
            }
            string sql = "INSERT INTO " + Q(TUsers) + " (" + string.Join(", ", cols.Select(x => Q(x))) +
                         ") VALUES (" + string.Join(", ", cols.Select(x => "?")) + ")";
            Exec(sql, vals.ToArray());
        }

        /// <summary>Регистрирует обычного пользователя. Возвращает текст ошибки или null.</summary>
        public static string Register(string login, string pass, string name, string email)
        {
            if (LoginExists(login)) return "Пользователь с таким логином уже существует.";
            InsertUser(login, pass, name, email, "пользователь");
            return null;
        }

        public static User Authenticate(string login, string pass)
        {
            DataTable dt = Query(
                "SELECT " + Q(UId) + " AS a_id, " + Q(ULogin) + " AS a_login, " + Q(UPass) + " AS a_pass, " +
                Q(UName) + " AS a_name, " + Q(URole) + " AS a_role FROM " + Q(TUsers) +
                " WHERE " + Q(ULogin) + "=?", login);

            foreach (DataRow r in dt.Rows)
            {
                if (string.Equals(S(r["a_pass"]), pass, StringComparison.Ordinal))
                {
                    User u = new User();
                    u.Id = I(r["a_id"]);
                    u.Login = S(r["a_login"]);
                    u.Name = S(r["a_name"]);
                    u.Role = S(r["a_role"]);
                    return u;
                }
            }
            return null;
        }

        // ---------- Голосования ----------

        private static string PollSelect()
        {
            return "SELECT " + Q(PId) + " AS a_id, " + Q(PTitle) + " AS a_title, " + Q(PDesc) + " AS a_desc, " +
                   Q(PStart) + " AS a_start, " + Q(PEnd) + " AS a_end, " + Q(PActive) + " AS a_active FROM " + Q(TPolls);
        }

        private static Poll PollFromRow(DataRow r)
        {
            Poll p = new Poll();
            p.Id = I(r["a_id"]);
            p.Title = S(r["a_title"]);
            p.Description = S(r["a_desc"]);
            p.Start = D(r["a_start"]);
            p.End = D(r["a_end"]);
            p.Active = B(r["a_active"]);
            return p;
        }

        public static List<Poll> GetPolls(int userId)
        {
            List<Poll> list = new List<Poll>();
            DataTable dt = Query(PollSelect() + " ORDER BY " + Q(PId) + " DESC");

            Dictionary<int, int> counts = new Dictionary<int, int>();
            DataTable dc = Query("SELECT " + Q(VPoll) + " AS a_poll, COUNT(*) AS a_cnt FROM " + Q(TVotes) +
                                 " GROUP BY " + Q(VPoll));
            foreach (DataRow r in dc.Rows) counts[I(r["a_poll"])] = I(r["a_cnt"]);

            HashSet<int> voted = new HashSet<int>();
            DataTable dv = Query("SELECT " + Q(VPoll) + " AS a_poll FROM " + Q(TVotes) +
                                 " WHERE " + Q(VUser) + "=?", userId);
            foreach (DataRow r in dv.Rows) voted.Add(I(r["a_poll"]));

            foreach (DataRow r in dt.Rows)
            {
                Poll p = PollFromRow(r);
                int n;
                counts.TryGetValue(p.Id, out n);
                p.Votes = n;
                p.Voted = voted.Contains(p.Id);
                list.Add(p);
            }
            return list;
        }

        public static Poll GetPoll(int id)
        {
            DataTable dt = Query(PollSelect() + " WHERE " + Q(PId) + "=?", id);
            if (dt.Rows.Count == 0) return null;
            return PollFromRow(dt.Rows[0]);
        }

        public static int CreatePoll(string title, string desc, DateTime start, DateTime end, bool active)
        {
            string sql = "INSERT INTO " + Q(TPolls) + " (" + Q(PTitle) + ", " + Q(PDesc) + ", " + Q(PStart) + ", " +
                         Q(PEnd) + ", " + Q(PActive) + ") VALUES (?, ?, ?, ?, ?)";
            return InsertGetId(sql, title, string.IsNullOrWhiteSpace(desc) ? null : desc, start.Date, end.Date, active);
        }

        public static void UpdatePoll(int id, string title, string desc, DateTime start, DateTime end, bool active)
        {
            string sql = "UPDATE " + Q(TPolls) + " SET " + Q(PTitle) + "=?, " + Q(PDesc) + "=?, " + Q(PStart) + "=?, " +
                         Q(PEnd) + "=?, " + Q(PActive) + "=? WHERE " + Q(PId) + "=?";
            Exec(sql, title, string.IsNullOrWhiteSpace(desc) ? null : desc, start.Date, end.Date, active, id);
        }

        public static void SetActive(int id, bool active)
        {
            Exec("UPDATE " + Q(TPolls) + " SET " + Q(PActive) + "=? WHERE " + Q(PId) + "=?", active, id);
        }

        public static void DeletePoll(int id)
        {
            Exec("DELETE FROM " + Q(TVotes) + " WHERE " + Q(VPoll) + "=?", id);
            Exec("DELETE FROM " + Q(TOptions) + " WHERE " + Q(OPoll) + "=?", id);
            Exec("DELETE FROM " + Q(TPolls) + " WHERE " + Q(PId) + "=?", id);
        }

        // ---------- Варианты ответов ----------

        public static List<Option> GetOptions(int pollId)
        {
            List<Option> list = new List<Option>();
            DataTable dt = Query("SELECT " + Q(OId) + " AS a_id, " + Q(OText) + " AS a_text FROM " + Q(TOptions) +
                                 " WHERE " + Q(OPoll) + "=? ORDER BY " + Q(OId), pollId);
            foreach (DataRow r in dt.Rows)
            {
                Option o = new Option();
                o.Id = I(r["a_id"]);
                o.Text = S(r["a_text"]);
                list.Add(o);
            }
            return list;
        }

        public static void AddOption(int pollId, string text)
        {
            Exec("INSERT INTO " + Q(TOptions) + " (" + Q(OPoll) + ", " + Q(OText) + ") VALUES (?, ?)", pollId, text);
        }

        public static void UpdateOption(int optionId, string text)
        {
            Exec("UPDATE " + Q(TOptions) + " SET " + Q(OText) + "=? WHERE " + Q(OId) + "=?", text, optionId);
        }

        public static void DeleteOption(int optionId)
        {
            Exec("DELETE FROM " + Q(TVotes) + " WHERE " + Q(VOption) + "=?", optionId);
            Exec("DELETE FROM " + Q(TOptions) + " WHERE " + Q(OId) + "=?", optionId);
        }

        // ---------- Голоса ----------

        public static bool HasVoted(int userId, int pollId)
        {
            object n = Scalar("SELECT COUNT(*) FROM " + Q(TVotes) + " WHERE " + Q(VUser) + "=? AND " + Q(VPoll) + "=?",
                              userId, pollId);
            return I(n) > 0;
        }

        /// <summary>Записывает голос. Возвращает текст ошибки или null при успехе.</summary>
        public static string Vote(int userId, int pollId, int optionId)
        {
            Poll poll = GetPoll(pollId);
            if (poll == null) return "Голосование не найдено.";
            if (!poll.IsOpen) return "Голосование недоступно: " + poll.Status.ToLowerInvariant() + ".";
            if (HasVoted(userId, pollId)) return "Вы уже голосовали в этом голосовании. Повторное голосование запрещено.";

            object n = Scalar("SELECT COUNT(*) FROM " + Q(TOptions) + " WHERE " + Q(OId) + "=? AND " + Q(OPoll) + "=?",
                              optionId, pollId);
            if (I(n) == 0) return "Вариант ответа не найден.";

            List<string> cols = new List<string> { VUser, VPoll, VOption };
            List<object> vals = new List<object> { userId, pollId, optionId };
            if (VDate != null)
            {
                cols.Add(VDate);
                vals.Add(DateTime.Now);
            }
            string sql = "INSERT INTO " + Q(TVotes) + " (" + string.Join(", ", cols.Select(x => Q(x))) +
                         ") VALUES (" + string.Join(", ", cols.Select(x => "?")) + ")";
            try
            {
                Exec(sql, vals.ToArray());
            }
            catch (OleDbException)
            {
                return "Не удалось сохранить голос. Возможно, вы уже голосовали в этом голосовании.";
            }
            return null;
        }

        public static List<ResultRow> GetResults(int pollId)
        {
            List<Option> opts = GetOptions(pollId);

            Dictionary<int, int> counts = new Dictionary<int, int>();
            DataTable dt = Query("SELECT " + Q(VOption) + " AS a_opt, COUNT(*) AS a_cnt FROM " + Q(TVotes) +
                                 " WHERE " + Q(VPoll) + "=? GROUP BY " + Q(VOption), pollId);
            foreach (DataRow r in dt.Rows) counts[I(r["a_opt"])] = I(r["a_cnt"]);

            int total = counts.Values.Sum();
            List<ResultRow> res = new List<ResultRow>();
            foreach (Option o in opts)
            {
                int n;
                counts.TryGetValue(o.Id, out n);
                ResultRow row = new ResultRow();
                row.Text = o.Text;
                row.Count = n;
                row.Percent = total == 0 ? 0 : n * 100.0 / total;
                res.Add(row);
            }
            return res;
        }
    }
}
