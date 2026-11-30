using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Voting
{
    public partial class MainForm : Form
    {
        private readonly User _user;

        public bool LogoutRequested { get; private set; }

        public MainForm(User user)
        {
            InitializeComponent();
            _user = user;

            lblHello.Text = _user.Name + "  ·  " + _user.RoleTitle;
            btnCreate.Visible = _user.IsAdmin;
            btnEdit.Visible = _user.IsAdmin;
            btnToggle.Visible = _user.IsAdmin;
            btnDelete.Visible = _user.IsAdmin;

            dgv.AutoGenerateColumns = false;
            Ui.StyleHeader(dgv);
        }

        private void MainForm_Shown(object sender, EventArgs e)
        {
            LoadPolls();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            LogoutRequested = true;
            Close();
        }

        private void btnVote_Click(object sender, EventArgs e) { DoVote(); }
        private void btnResults_Click(object sender, EventArgs e) { DoResults(); }
        private void btnCreate_Click(object sender, EventArgs e) { DoCreate(); }
        private void btnEdit_Click(object sender, EventArgs e) { DoEdit(); }
        private void btnToggle_Click(object sender, EventArgs e) { DoToggle(); }
        private void btnDelete_Click(object sender, EventArgs e) { DoDelete(); }
        private void btnRefresh_Click(object sender, EventArgs e) { LoadPolls(); }
        private void chkOpen_CheckedChanged(object sender, EventArgs e) { LoadPolls(); }

        private void dgv_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) DoResults();
        }

        private void dgv_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            foreach (DataGridViewRow row in dgv.Rows)
            {
                PollRow r = row.DataBoundItem as PollRow;
                if (r != null && r.Status != "Открыто")
                    row.DefaultCellStyle.ForeColor = Color.Gray;
            }
        }

        private Poll SelectedPoll()
        {
            if (dgv.CurrentRow == null) return null;
            PollRow r = dgv.CurrentRow.DataBoundItem as PollRow;
            return r == null ? null : r.Source;
        }

        private void LoadPolls()
        {
            try
            {
                Poll cur = SelectedPoll();
                int keep = cur == null ? 0 : cur.Id;

                List<Poll> polls = Db.GetPolls(_user.Id);
                List<PollRow> rows = polls
                    .Where(p => !chkOpen.Checked || p.IsOpen)
                    .Select(p => new PollRow(p))
                    .ToList();

                dgv.DataSource = rows;

                if (keep != 0)
                {
                    foreach (DataGridViewRow row in dgv.Rows)
                    {
                        PollRow r = row.DataBoundItem as PollRow;
                        if (r != null && r.Source.Id == keep)
                        {
                            dgv.CurrentCell = row.Cells[0];
                            break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Ui.Error("Не удалось загрузить голосования:\n" + ex.Message);
            }
        }

        private Poll RequirePoll()
        {
            Poll p = SelectedPoll();
            if (p == null) Ui.Info("Выберите голосование в списке.");
            return p;
        }

        private void DoVote()
        {
            Poll sel = RequirePoll();
            if (sel == null) return;

            try
            {
                Poll poll = Db.GetPoll(sel.Id);
                if (poll == null) { Ui.Warn("Голосование не найдено."); LoadPolls(); return; }
                if (!poll.IsOpen)
                {
                    Ui.Info("Голосование недоступно: " + poll.Status.ToLowerInvariant() + ".");
                    return;
                }
                if (Db.HasVoted(_user.Id, poll.Id))
                {
                    Ui.Info("Вы уже голосовали в этом голосовании. Повторное голосование запрещено.");
                    return;
                }

                using (VoteForm f = new VoteForm(poll, _user))
                {
                    f.ShowDialog(this);
                }
                LoadPolls();
            }
            catch (Exception ex)
            {
                Ui.Error("Ошибка:\n" + ex.Message);
            }
        }

        private void DoResults()
        {
            Poll sel = RequirePoll();
            if (sel == null) return;
            try
            {
                Poll poll = Db.GetPoll(sel.Id);
                if (poll == null) { Ui.Warn("Голосование не найдено."); LoadPolls(); return; }
                using (ResultsForm f = new ResultsForm(poll))
                {
                    f.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                Ui.Error("Ошибка:\n" + ex.Message);
            }
        }

        private void DoCreate()
        {
            using (VotingEditForm f = new VotingEditForm(null))
            {
                if (f.ShowDialog(this) == DialogResult.OK) LoadPolls();
            }
        }

        private void DoEdit()
        {
            Poll sel = RequirePoll();
            if (sel == null) return;
            try
            {
                Poll poll = Db.GetPoll(sel.Id);
                if (poll == null) { Ui.Warn("Голосование не найдено."); LoadPolls(); return; }
                using (VotingEditForm f = new VotingEditForm(poll))
                {
                    if (f.ShowDialog(this) == DialogResult.OK) LoadPolls();
                }
            }
            catch (Exception ex)
            {
                Ui.Error("Ошибка:\n" + ex.Message);
            }
        }

        private void DoToggle()
        {
            Poll sel = RequirePoll();
            if (sel == null) return;
            try
            {
                Db.SetActive(sel.Id, !sel.Active);
                LoadPolls();
            }
            catch (Exception ex)
            {
                Ui.Error("Ошибка:\n" + ex.Message);
            }
        }

        private void DoDelete()
        {
            Poll sel = RequirePoll();
            if (sel == null) return;
            if (!Ui.Ask("Удалить голосование «" + sel.Title + "» вместе с вариантами ответов и всеми голосами?")) return;
            try
            {
                Db.DeletePoll(sel.Id);
                LoadPolls();
            }
            catch (Exception ex)
            {
                Ui.Error("Не удалось удалить:\n" + ex.Message);
            }
        }
    }
}
