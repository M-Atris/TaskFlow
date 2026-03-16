namespace ToDoList.Resources
{
    partial class frmInfoBtn
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.LpQuickSeleck = new System.Windows.Forms.Label();
            this.cbTypeSelect = new System.Windows.Forms.ComboBox();
            this.TbTaskType = new System.Windows.Forms.TextBox();
            this.lpTaskType = new System.Windows.Forms.Label();
            this.LpDeadline = new System.Windows.Forms.Label();
            this.LpTask = new System.Windows.Forms.Label();
            this.LpTaskDetalis = new System.Windows.Forms.Label();
            this.TbTaskInputText = new System.Windows.Forms.TextBox();
            this.TpDate = new System.Windows.Forms.Label();
            this.LpImage = new System.Windows.Forms.Label();
            this.PbPurpppleEffect = new System.Windows.Forms.PictureBox();
            this.PbCurrentPic = new System.Windows.Forms.PictureBox();
            this.btnCancel = new System.Windows.Forms.Button();
            this.PbWhiteEffect = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.PbPurpppleEffect)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PbCurrentPic)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PbWhiteEffect)).BeginInit();
            this.SuspendLayout();
            // 
            // LpQuickSeleck
            // 
            this.LpQuickSeleck.AutoSize = true;
            this.LpQuickSeleck.BackColor = System.Drawing.Color.Transparent;
            this.LpQuickSeleck.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LpQuickSeleck.ForeColor = System.Drawing.Color.White;
            this.LpQuickSeleck.Location = new System.Drawing.Point(476, 262);
            this.LpQuickSeleck.Name = "LpQuickSeleck";
            this.LpQuickSeleck.Size = new System.Drawing.Size(116, 24);
            this.LpQuickSeleck.TabIndex = 38;
            this.LpQuickSeleck.Text = "Quick Select";
            // 
            // cbTypeSelect
            // 
            this.cbTypeSelect.DropDownHeight = 70;
            this.cbTypeSelect.Enabled = false;
            this.cbTypeSelect.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbTypeSelect.FormattingEnabled = true;
            this.cbTypeSelect.IntegralHeight = false;
            this.cbTypeSelect.ItemHeight = 24;
            this.cbTypeSelect.Items.AddRange(new object[] {
            "Completed",
            "Home",
            "Personal",
            "Work"});
            this.cbTypeSelect.Location = new System.Drawing.Point(471, 289);
            this.cbTypeSelect.Name = "cbTypeSelect";
            this.cbTypeSelect.Size = new System.Drawing.Size(121, 32);
            this.cbTypeSelect.Sorted = true;
            this.cbTypeSelect.TabIndex = 37;
            this.cbTypeSelect.Text = "Home";
            // 
            // TbTaskType
            // 
            this.TbTaskType.Enabled = false;
            this.TbTaskType.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TbTaskType.Location = new System.Drawing.Point(175, 291);
            this.TbTaskType.MaxLength = 9;
            this.TbTaskType.Name = "TbTaskType";
            this.TbTaskType.Size = new System.Drawing.Size(290, 31);
            this.TbTaskType.TabIndex = 34;
            // 
            // lpTaskType
            // 
            this.lpTaskType.AutoSize = true;
            this.lpTaskType.BackColor = System.Drawing.Color.Transparent;
            this.lpTaskType.Font = new System.Drawing.Font("Segoe Print", 15.75F, System.Drawing.FontStyle.Bold);
            this.lpTaskType.ForeColor = System.Drawing.Color.White;
            this.lpTaskType.Location = new System.Drawing.Point(12, 292);
            this.lpTaskType.Name = "lpTaskType";
            this.lpTaskType.Size = new System.Drawing.Size(137, 37);
            this.lpTaskType.TabIndex = 33;
            this.lpTaskType.Text = "Task Type :";
            // 
            // LpDeadline
            // 
            this.LpDeadline.AutoSize = true;
            this.LpDeadline.BackColor = System.Drawing.Color.Transparent;
            this.LpDeadline.Font = new System.Drawing.Font("Segoe Print", 15.75F, System.Drawing.FontStyle.Bold);
            this.LpDeadline.ForeColor = System.Drawing.Color.White;
            this.LpDeadline.Location = new System.Drawing.Point(12, 209);
            this.LpDeadline.Name = "LpDeadline";
            this.LpDeadline.Size = new System.Drawing.Size(122, 37);
            this.LpDeadline.TabIndex = 31;
            this.LpDeadline.Text = "Deadline :";
            // 
            // LpTask
            // 
            this.LpTask.AutoSize = true;
            this.LpTask.BackColor = System.Drawing.Color.Transparent;
            this.LpTask.Font = new System.Drawing.Font("Segoe Print", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LpTask.ForeColor = System.Drawing.Color.White;
            this.LpTask.Location = new System.Drawing.Point(-2, 136);
            this.LpTask.Name = "LpTask";
            this.LpTask.Size = new System.Drawing.Size(78, 37);
            this.LpTask.TabIndex = 30;
            this.LpTask.Text = "Task :";
            // 
            // LpTaskDetalis
            // 
            this.LpTaskDetalis.AutoSize = true;
            this.LpTaskDetalis.BackColor = System.Drawing.Color.Transparent;
            this.LpTaskDetalis.Font = new System.Drawing.Font("Segoe Print", 48F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LpTaskDetalis.ForeColor = System.Drawing.Color.White;
            this.LpTaskDetalis.Location = new System.Drawing.Point(92, 9);
            this.LpTaskDetalis.Name = "LpTaskDetalis";
            this.LpTaskDetalis.Size = new System.Drawing.Size(432, 112);
            this.LpTaskDetalis.TabIndex = 27;
            this.LpTaskDetalis.Text = "Task Details";
            // 
            // TbTaskInputText
            // 
            this.TbTaskInputText.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TbTaskInputText.Location = new System.Drawing.Point(82, 142);
            this.TbTaskInputText.MaxLength = 60;
            this.TbTaskInputText.Name = "TbTaskInputText";
            this.TbTaskInputText.ReadOnly = true;
            this.TbTaskInputText.Size = new System.Drawing.Size(539, 31);
            this.TbTaskInputText.TabIndex = 28;
            // 
            // TpDate
            // 
            this.TpDate.AutoSize = true;
            this.TpDate.BackColor = System.Drawing.Color.Transparent;
            this.TpDate.Font = new System.Drawing.Font("Segoe Print", 15.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TpDate.ForeColor = System.Drawing.Color.White;
            this.TpDate.Location = new System.Drawing.Point(124, 209);
            this.TpDate.Name = "TpDate";
            this.TpDate.Size = new System.Drawing.Size(143, 37);
            this.TpDate.TabIndex = 43;
            this.TpDate.Text = "Task Details";
            // 
            // LpImage
            // 
            this.LpImage.AutoSize = true;
            this.LpImage.BackColor = System.Drawing.Color.Transparent;
            this.LpImage.Font = new System.Drawing.Font("Segoe Print", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LpImage.ForeColor = System.Drawing.Color.White;
            this.LpImage.Location = new System.Drawing.Point(29, 359);
            this.LpImage.Name = "LpImage";
            this.LpImage.Size = new System.Drawing.Size(120, 47);
            this.LpImage.TabIndex = 45;
            this.LpImage.Text = "Image :";
            // 
            // PbPurpppleEffect
            // 
            this.PbPurpppleEffect.Image = global::ToDoList.Properties.Resources.Designer_Studio_effects_vid1__15_;
            this.PbPurpppleEffect.Location = new System.Drawing.Point(-11, 332);
            this.PbPurpppleEffect.Name = "PbPurpppleEffect";
            this.PbPurpppleEffect.Size = new System.Drawing.Size(659, 388);
            this.PbPurpppleEffect.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.PbPurpppleEffect.TabIndex = 48;
            this.PbPurpppleEffect.TabStop = false;
            // 
            // PbCurrentPic
            // 
            this.PbCurrentPic.Image = global::ToDoList.Properties.Resources.Complete;
            this.PbCurrentPic.Location = new System.Drawing.Point(224, 359);
            this.PbCurrentPic.Name = "PbCurrentPic";
            this.PbCurrentPic.Size = new System.Drawing.Size(200, 200);
            this.PbCurrentPic.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.PbCurrentPic.TabIndex = 46;
            this.PbCurrentPic.TabStop = false;
            // 
            // btnCancel
            // 
            this.btnCancel.BackgroundImage = global::ToDoList.Properties.Resources._3dWhite;
            this.btnCancel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnCancel.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 30F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.btnCancel.Location = new System.Drawing.Point(166, 581);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(299, 111);
            this.btnCancel.TabIndex = 44;
            this.btnCancel.Text = "Go Back";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            this.btnCancel.MouseLeave += new System.EventHandler(this.btnCancel_MouseLeave);
            this.btnCancel.MouseHover += new System.EventHandler(this.btnCancel_MouseHover);
            // 
            // PbWhiteEffect
            // 
            this.PbWhiteEffect.Image = global::ToDoList.Properties.Resources._11Designer_Studio_effects_vid1__14_;
            this.PbWhiteEffect.Location = new System.Drawing.Point(-11, 409);
            this.PbWhiteEffect.Name = "PbWhiteEffect";
            this.PbWhiteEffect.Size = new System.Drawing.Size(171, 311);
            this.PbWhiteEffect.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.PbWhiteEffect.TabIndex = 47;
            this.PbWhiteEffect.TabStop = false;
            // 
            // frmInfoBtn
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.ClientSize = new System.Drawing.Size(633, 704);
            this.Controls.Add(this.LpImage);
            this.Controls.Add(this.PbCurrentPic);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.PbWhiteEffect);
            this.Controls.Add(this.TpDate);
            this.Controls.Add(this.LpQuickSeleck);
            this.Controls.Add(this.cbTypeSelect);
            this.Controls.Add(this.TbTaskType);
            this.Controls.Add(this.lpTaskType);
            this.Controls.Add(this.LpDeadline);
            this.Controls.Add(this.LpTask);
            this.Controls.Add(this.LpTaskDetalis);
            this.Controls.Add(this.TbTaskInputText);
            this.Controls.Add(this.PbPurpppleEffect);
            this.Name = "frmInfoBtn";
            this.Text = "frmInfo";
            ((System.ComponentModel.ISupportInitialize)(this.PbPurpppleEffect)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PbCurrentPic)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PbWhiteEffect)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label LpQuickSeleck;
        private System.Windows.Forms.ComboBox cbTypeSelect;
        private System.Windows.Forms.TextBox TbTaskType;
        private System.Windows.Forms.Label lpTaskType;
        private System.Windows.Forms.Label LpDeadline;
        private System.Windows.Forms.Label LpTask;
        private System.Windows.Forms.Label LpTaskDetalis;
        private System.Windows.Forms.TextBox TbTaskInputText;
        private System.Windows.Forms.Label TpDate;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.PictureBox PbCurrentPic;
        private System.Windows.Forms.Label LpImage;
        private System.Windows.Forms.PictureBox PbWhiteEffect;
        private System.Windows.Forms.PictureBox PbPurpppleEffect;
    }
}