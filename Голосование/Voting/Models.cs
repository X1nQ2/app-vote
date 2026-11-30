using System;

namespace Voting
{
    public class User
    {
        public int Id;
        public string Login;
        public string Name;
        public string Role;

        public bool IsAdmin
        {
            get { return (Role ?? "").Trim().ToLowerInvariant().StartsWith("админ"); }
        }

        public string RoleTitle
        {
            get { return IsAdmin ? "администратор" : "пользователь"; }
        }
    }

    public class Poll
    {
        public int Id;
        public string Title;
        public string Description;
        public DateTime? Start;
        public DateTime? End;
        public bool Active;
        public int Votes;
        public bool Voted;

        public string Status
        {
            get
            {
                if (!Active) return "Закрыто";
                DateTime today = DateTime.Today;
                if (Start.HasValue && today < Start.Value.Date) return "Не начато";
                if (End.HasValue && today > End.Value.Date) return "Завершено";
                return "Открыто";
            }
        }

        public bool IsOpen
        {
            get { return Status == "Открыто"; }
        }
    }

    public class Option
    {
        public int Id;
        public string Text;
        public bool Dirty;

        public override string ToString()
        {
            return Text;
        }
    }

    public class ResultRow
    {
        public string Text;
        public int Count;
        public double Percent;
    }

    /// <summary>Строка таблицы голосований на главной форме.</summary>
    public class PollRow
    {
        public Poll Source { get; private set; }
        public string Title { get; private set; }
        public string Description { get; private set; }
        public string Start { get; private set; }
        public string End { get; private set; }
        public string Status { get; private set; }
        public int Votes { get; private set; }
        public string Voted { get; private set; }

        public PollRow(Poll p)
        {
            Source = p;
            Title = p.Title;
            Description = p.Description;
            Start = p.Start.HasValue ? p.Start.Value.ToString("dd.MM.yyyy") : "";
            End = p.End.HasValue ? p.End.Value.ToString("dd.MM.yyyy") : "";
            Status = p.Status;
            Votes = p.Votes;
            Voted = p.Voted ? "Да" : "Нет";
        }
    }
}
