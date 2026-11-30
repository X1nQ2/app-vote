using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Voting
{
    public partial class VotingEditForm : Form
    {
        private readonly Poll _poll;
        private readonly List<Option> _options = new List<Option>();
        private readonly List<int> _removed = new List<int>();

        public VotingEditForm(Poll poll)
        {
            InitializeComponent();
            _poll = poll;

            if (poll == null)
            {
                Text = "Новое голосование";
                dtStart.Value = DateTime.Today;
                dtEnd.Value = DateTime.Today.AddDays(7);
            }
            else
            {
                Text = "Редактирование голосования";
                txtTitle.Text = poll.Title;
                txtDesc.Text = poll.Description;
                dtStart.Value = Clamp(poll.Start ?? DateTime.Today);
                dtEnd.Value = Clamp(poll.End ?? DateTime.Today.AddDays(7));
                chkActive.Checked = poll.Active;
                _options.AddRange(Db.GetOptions(poll.Id));
            }
            RefreshList();
        }

        private static DateTime Clamp(DateTime d)
        {
            if (d < DateTimePicker.MinimumDateTime) return DateTimePicker.MinimumDateTime;
            if (d > DateTimePicker.MaximumDateTime) return DateTimePicker.MaximumDateTime;
            return d;
        }

        private void RefreshList()
        {
            int sel = lstOptions.SelectedIndex;
            lstOptions.Items.Clear();
            foreach (Option o in _options) lstOptions.Items.Add(o.Text);
            if (sel >= 0 && sel < lstOptions.Items.Count) lstOptions.SelectedIndex = sel;
        }

        private bool Exists(string text, Option except)
        {
            return _options.Any(o => !object.ReferenceEquals(o, except) &&
                                     string.Equals(o.Text, text, StringComparison.OrdinalIgnoreCase));
        }

        private void lstOptions_SelectedIndexChanged(object sender, EventArgs e)
        {
            int i = lstOptions.SelectedIndex;
            if (i >= 0 && i < _options.Count) txtOption.Text = _options[i].Text;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string t = txtOption.Text.Trim();
            if (t.Length == 0) { Ui.Warn("Введите текст варианта ответа."); txtOption.Focus(); return; }
            if (Exists(t, null)) { Ui.Warn("Такой вариант уже есть."); return; }

            Option o = new Option();
            o.Id = 0;
            o.Text = t;
            _options.Add(o);
            txtOption.Clear();
            lstOptions.SelectedIndex = -1;
            RefreshList();
            txtOption.Focus();
        }

        private void btnChange_Click(object sender, EventArgs e)
        {
            int i = lstOptions.SelectedIndex;
            if (i < 0 || i >= _options.Count) { Ui.Info("Выберите вариант в списке."); return; }
            string t = txtOption.Text.Trim();
            if (t.Length == 0) { Ui.Warn("Введите текст варианта ответа."); txtOption.Focus(); return; }
            if (Exists(t, _options[i])) { Ui.Warn("Такой вариант уже есть."); return; }

            _options[i].Text = t;
            _options[i].Dirty = true;
            RefreshList();
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            int i = lstOptions.SelectedIndex;
            if (i < 0 || i >= _options.Count) { Ui.Info("Выберите вариант в списке."); return; }

            Option o = _options[i];
            if (o.Id > 0)
            {
                if (!Ui.Ask("Вариант «" + o.Text + "» будет удалён вместе с голосами за него. Продолжить?")) return;
                _removed.Add(o.Id);
            }
            _options.RemoveAt(i);
            txtOption.Clear();
            lstOptions.SelectedIndex = -1;
            RefreshList();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string title = txtTitle.Text.Trim();
            if (title.Length == 0) { Ui.Warn("Введите название голосования."); txtTitle.Focus(); return; }
            if (dtEnd.Value.Date < dtStart.Value.Date)
            {
                Ui.Warn("Дата окончания не может быть раньше даты начала.");
                return;
            }
            if (_options.Count < 2) { Ui.Warn("Добавьте не менее двух вариантов ответа."); return; }

            try
            {
                int id;
                if (_poll == null)
                {
                    id = Db.CreatePoll(title, txtDesc.Text.Trim(), dtStart.Value, dtEnd.Value, chkActive.Checked);
                }
                else
                {
                    id = _poll.Id;
                    Db.UpdatePoll(id, title, txtDesc.Text.Trim(), dtStart.Value, dtEnd.Value, chkActive.Checked);
                }

                foreach (int rid in _removed) Db.DeleteOption(rid);
                foreach (Option o in _options)
                {
                    if (o.Id == 0) Db.AddOption(id, o.Text);
                    else if (o.Dirty) Db.UpdateOption(o.Id, o.Text);
                }

                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                Ui.Error("Не удалось сохранить голосование:\n" + ex.Message);
            }
        }
    }
}
