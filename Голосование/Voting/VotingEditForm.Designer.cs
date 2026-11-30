namespace Voting
{
    partial class VotingEditForm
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
            this.lblName = new System.Windows.Forms.Label();
            this.txtTitle = new System.Windows.Forms.TextBox();
            this.lblDesc = new System.Windows.Forms.Label();
            this.txtDesc = new System.Windows.Forms.TextBox();
            this.lblStart = new System.Windows.Forms.Label();
            this.dtStart = new System.Windows.Forms.DateTimePicker();
            this.lblEnd = new System.Windows.Forms.Label();
            this.dtEnd = new System.Windows.Forms.DateTimePicker();
            this.chkActive = new System.Windows.Forms.CheckBox();
            this.lblOptions = new System.Windows.Forms.Label();
            this.lstOptions = new System.Windows.Forms.ListBox();
            this.txtOption = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnChange = new System.Windows.Forms.Button();
            this.btnRemove = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(20, 14);
            this.lblName.Text = "Название *";
            this.lblName.TabIndex = 0;
            this.lblName.Name = "lblName";
            // 
            // txtTitle
            // 
            this.txtTitle.Location = new System.Drawing.Point(22, 38);
            this.txtTitle.Size = new System.Drawing.Size(516, 27);
            this.txtTitle.TabIndex = 1;
            this.txtTitle.Name = "txtTitle";
            // 
            // lblDesc
            // 
            this.lblDesc.AutoSize = true;
            this.lblDesc.Location = new System.Drawing.Point(20, 76);
            this.lblDesc.Text = "Описание";
            this.lblDesc.TabIndex = 2;
            this.lblDesc.Name = "lblDesc";
            // 
            // txtDesc
            // 
            this.txtDesc.Location = new System.Drawing.Point(22, 100);
            this.txtDesc.Multiline = true;
            this.txtDesc.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDesc.Size = new System.Drawing.Size(516, 72);
            this.txtDesc.TabIndex = 3;
            this.txtDesc.Name = "txtDesc";
            // 
            // lblStart
            // 
            this.lblStart.AutoSize = true;
            this.lblStart.Location = new System.Drawing.Point(20, 184);
            this.lblStart.Text = "Дата начала";
            this.lblStart.TabIndex = 4;
            this.lblStart.Name = "lblStart";
            // 
            // dtStart
            // 
            this.dtStart.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtStart.Location = new System.Drawing.Point(22, 208);
            this.dtStart.Size = new System.Drawing.Size(160, 27);
            this.dtStart.TabIndex = 5;
            this.dtStart.Name = "dtStart";
            // 
            // lblEnd
            // 
            this.lblEnd.AutoSize = true;
            this.lblEnd.Location = new System.Drawing.Point(200, 184);
            this.lblEnd.Text = "Дата окончания";
            this.lblEnd.TabIndex = 6;
            this.lblEnd.Name = "lblEnd";
            // 
            // dtEnd
            // 
            this.dtEnd.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtEnd.Location = new System.Drawing.Point(202, 208);
            this.dtEnd.Size = new System.Drawing.Size(160, 27);
            this.dtEnd.TabIndex = 7;
            this.dtEnd.Name = "dtEnd";
            // 
            // chkActive
            // 
            this.chkActive.AutoSize = true;
            this.chkActive.Checked = true;
            this.chkActive.Location = new System.Drawing.Point(390, 211);
            this.chkActive.Text = "Активно";
            this.chkActive.UseVisualStyleBackColor = true;
            this.chkActive.TabIndex = 8;
            this.chkActive.Name = "chkActive";
            // 
            // lblOptions
            // 
            this.lblOptions.AutoSize = true;
            this.lblOptions.Location = new System.Drawing.Point(20, 250);
            this.lblOptions.Text = "Варианты ответов (не менее двух) *";
            this.lblOptions.TabIndex = 9;
            this.lblOptions.Name = "lblOptions";
            // 
            // lstOptions
            // 
            this.lstOptions.FormattingEnabled = true;
            this.lstOptions.HorizontalScrollbar = true;
            this.lstOptions.ItemHeight = 20;
            this.lstOptions.Location = new System.Drawing.Point(22, 276);
            this.lstOptions.Size = new System.Drawing.Size(516, 164);
            this.lstOptions.TabIndex = 10;
            this.lstOptions.Name = "lstOptions";
            this.lstOptions.SelectedIndexChanged += new System.EventHandler(this.lstOptions_SelectedIndexChanged);
            // 
            // txtOption
            // 
            this.txtOption.Location = new System.Drawing.Point(22, 446);
            this.txtOption.Size = new System.Drawing.Size(516, 27);
            this.txtOption.TabIndex = 11;
            this.txtOption.Name = "txtOption";
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(22, 482);
            this.btnAdd.Size = new System.Drawing.Size(120, 34);
            this.btnAdd.Text = "Добавить";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.TabIndex = 12;
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnChange
            // 
            this.btnChange.Location = new System.Drawing.Point(150, 482);
            this.btnChange.Size = new System.Drawing.Size(120, 34);
            this.btnChange.Text = "Изменить";
            this.btnChange.UseVisualStyleBackColor = true;
            this.btnChange.TabIndex = 13;
            this.btnChange.Name = "btnChange";
            this.btnChange.Click += new System.EventHandler(this.btnChange_Click);
            // 
            // btnRemove
            // 
            this.btnRemove.Location = new System.Drawing.Point(278, 482);
            this.btnRemove.Size = new System.Drawing.Size(120, 34);
            this.btnRemove.Text = "Удалить";
            this.btnRemove.UseVisualStyleBackColor = true;
            this.btnRemove.TabIndex = 14;
            this.btnRemove.Name = "btnRemove";
            this.btnRemove.Click += new System.EventHandler(this.btnRemove_Click);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(308, 594);
            this.btnSave.Size = new System.Drawing.Size(110, 38);
            this.btnSave.Text = "Сохранить";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.TabIndex = 15;
            this.btnSave.Name = "btnSave";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(428, 594);
            this.btnCancel.Size = new System.Drawing.Size(110, 38);
            this.btnCancel.Text = "Отмена";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.TabIndex = 16;
            this.btnCancel.Name = "btnCancel";
            // 
            // VotingEditForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(560, 650);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.CancelButton = this.btnCancel;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Голосование";
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.txtTitle);
            this.Controls.Add(this.lblDesc);
            this.Controls.Add(this.txtDesc);
            this.Controls.Add(this.lblStart);
            this.Controls.Add(this.dtStart);
            this.Controls.Add(this.lblEnd);
            this.Controls.Add(this.dtEnd);
            this.Controls.Add(this.chkActive);
            this.Controls.Add(this.lblOptions);
            this.Controls.Add(this.lstOptions);
            this.Controls.Add(this.txtOption);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnChange);
            this.Controls.Add(this.btnRemove);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);
            this.Name = "VotingEditForm";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtTitle;
        private System.Windows.Forms.Label lblDesc;
        private System.Windows.Forms.TextBox txtDesc;
        private System.Windows.Forms.Label lblStart;
        private System.Windows.Forms.DateTimePicker dtStart;
        private System.Windows.Forms.Label lblEnd;
        private System.Windows.Forms.DateTimePicker dtEnd;
        private System.Windows.Forms.CheckBox chkActive;
        private System.Windows.Forms.Label lblOptions;
        private System.Windows.Forms.ListBox lstOptions;
        private System.Windows.Forms.TextBox txtOption;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnChange;
        private System.Windows.Forms.Button btnRemove;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
    }
}
