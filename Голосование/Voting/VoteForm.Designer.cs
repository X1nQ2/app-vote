namespace Voting
{
    partial class VoteForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblDescription = new System.Windows.Forms.Label();
            this.lblHint = new System.Windows.Forms.Label();
            this.pnlOptions = new System.Windows.Forms.FlowLayoutPanel();
            this.lblNone = new System.Windows.Forms.Label();
            this.btnVote = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblTitle.Location = new System.Drawing.Point(20, 16);
            this.lblTitle.Size = new System.Drawing.Size(500, 56);
            this.lblTitle.Text = "Название";
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Name = "lblTitle";
            // 
            // lblDescription
            // 
            this.lblDescription.ForeColor = System.Drawing.Color.FromArgb(70, 70, 70);
            this.lblDescription.Location = new System.Drawing.Point(22, 76);
            this.lblDescription.Size = new System.Drawing.Size(496, 72);
            this.lblDescription.Text = "";
            this.lblDescription.TabIndex = 1;
            this.lblDescription.Name = "lblDescription";
            // 
            // lblHint
            // 
            this.lblHint.AutoSize = true;
            this.lblHint.Location = new System.Drawing.Point(22, 154);
            this.lblHint.Text = "Выберите один вариант:";
            this.lblHint.TabIndex = 2;
            this.lblHint.Name = "lblHint";
            // 
            // pnlOptions
            // 
            this.pnlOptions.AutoScroll = true;
            this.pnlOptions.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlOptions.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.pnlOptions.Location = new System.Drawing.Point(22, 182);
            this.pnlOptions.Size = new System.Drawing.Size(496, 280);
            this.pnlOptions.WrapContents = false;
            this.pnlOptions.TabIndex = 3;
            this.pnlOptions.Name = "pnlOptions";
            // 
            // lblNone
            // 
            this.lblNone.AutoSize = true;
            this.lblNone.Location = new System.Drawing.Point(30, 200);
            this.lblNone.Text = "В этом голосовании пока нет вариантов ответа.";
            this.lblNone.Visible = false;
            this.lblNone.TabIndex = 4;
            this.lblNone.Name = "lblNone";
            // 
            // btnVote
            // 
            this.btnVote.Location = new System.Drawing.Point(22, 478);
            this.btnVote.Size = new System.Drawing.Size(300, 40);
            this.btnVote.Text = "Проголосовать";
            this.btnVote.UseVisualStyleBackColor = true;
            this.btnVote.TabIndex = 5;
            this.btnVote.Name = "btnVote";
            this.btnVote.Click += new System.EventHandler(this.btnVote_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(334, 478);
            this.btnCancel.Size = new System.Drawing.Size(184, 40);
            this.btnCancel.Text = "Отмена";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.TabIndex = 6;
            this.btnCancel.Name = "btnCancel";
            // 
            // VoteForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(540, 560);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.CancelButton = this.btnCancel;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Голосование";
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblDescription);
            this.Controls.Add(this.lblHint);
            this.Controls.Add(this.pnlOptions);
            this.Controls.Add(this.lblNone);
            this.Controls.Add(this.btnVote);
            this.Controls.Add(this.btnCancel);
            this.Name = "VoteForm";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.FlowLayoutPanel pnlOptions;
        private System.Windows.Forms.Label lblNone;
        private System.Windows.Forms.Button btnVote;
        private System.Windows.Forms.Button btnCancel;
    }
}
