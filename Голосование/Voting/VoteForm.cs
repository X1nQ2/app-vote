using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Voting
{
    public partial class VoteForm : Form
    {
        private readonly Poll _poll;
        private readonly User _user;
        private readonly List<RadioButton> _radios = new List<RadioButton>();

        public VoteForm(Poll poll, User user)
        {
            InitializeComponent();
            _poll = poll;
            _user = user;

            lblTitle.Text = poll.Title;
            lblDescription.Text = string.IsNullOrWhiteSpace(poll.Description) ? "" : poll.Description;

            List<Option> options = Db.GetOptions(poll.Id);
            foreach (Option o in options)
            {
                RadioButton rb = new RadioButton();
                rb.Text = o.Text;
                rb.Tag = o;
                rb.AutoSize = true;
                rb.MaximumSize = new Size(440, 0);
                rb.Margin = new Padding(8, 8, 3, 4);
                pnlOptions.Controls.Add(rb);
                _radios.Add(rb);
            }

            btnVote.Enabled = options.Count > 0;
            lblNone.Visible = options.Count == 0;
            if (options.Count == 0) lblNone.BringToFront();
        }

        private void btnVote_Click(object sender, EventArgs e)
        {
            Option chosen = null;
            foreach (RadioButton rb in _radios)
            {
                if (rb.Checked) { chosen = (Option)rb.Tag; break; }
            }
            if (chosen == null)
            {
                Ui.Warn("Выберите вариант ответа.");
                return;
            }

            if (!Ui.Ask("Вы выбрали: «" + chosen.Text + "».\nГолосовать можно только один раз. Подтвердить?")) return;

            try
            {
                string err = Db.Vote(_user.Id, _poll.Id, chosen.Id);
                if (err != null)
                {
                    Ui.Warn(err);
                    DialogResult = DialogResult.Cancel;
                    return;
                }
                Ui.Info("Ваш голос учтён. Спасибо!");
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                Ui.Error("Не удалось сохранить голос:\n" + ex.Message);
            }
        }
    }
}
