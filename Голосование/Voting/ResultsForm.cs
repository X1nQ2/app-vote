using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Voting
{
    public partial class ResultsForm : Form
    {
        public ResultsForm(Poll poll)
        {
            InitializeComponent();
            Ui.StyleHeader(dgv);

            List<ResultRow> results = Db.GetResults(poll.Id);
            int total = results.Sum(r => r.Count);

            lblTitle.Text = poll.Title;
            lblInfo.Text = "Статус: " + poll.Status + "   ·   Всего голосов: " + total;

            int max = results.Count == 0 ? 0 : results.Max(r => r.Count);
            foreach (ResultRow r in results)
            {
                string bar = new string('█', (int)Math.Round(r.Percent / 5.0));
                int idx = dgv.Rows.Add(r.Text, r.Count, r.Percent.ToString("0.#") + " %", bar);
                if (max > 0 && r.Count == max)
                    dgv.Rows[idx].DefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                dgv.Rows[idx].Cells["colBar"].Style.ForeColor = Color.FromArgb(38, 70, 120);
            }
            dgv.ClearSelection();
        }
    }
}
