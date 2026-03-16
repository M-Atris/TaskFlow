namespace ToDoList
{
    partial class frmMainProgramForm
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
            this.MyTasksPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.TbTaskInputText = new System.Windows.Forms.TextBox();
            this.btnAddTask = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.TpTaskTextLenght = new System.Windows.Forms.Label();
            this.MyTaskTagsPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.TpTagName = new System.Windows.Forms.Label();
            this.tbSearch = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.LpDate = new System.Windows.Forms.Label();
            this.TpTodayIs = new System.Windows.Forms.Label();
            this.TpProgramNae = new System.Windows.Forms.Label();
            this.TpPeogramDes = new System.Windows.Forms.Label();
            this.btnSettings = new System.Windows.Forms.Button();
            this.PbIcon = new System.Windows.Forms.PictureBox();
            this.PbIconPerpelEffect = new System.Windows.Forms.PictureBox();
            this.PbIconPrjName = new System.Windows.Forms.PictureBox();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnSelectAll = new System.Windows.Forms.Button();
            this.PbSearchIcon = new System.Windows.Forms.PictureBox();
            this.pictureBox4 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.PcBlackDis = new System.Windows.Forms.PictureBox();
            this.PbBlueDes = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.PbIcon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PbIconPerpelEffect)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PbIconPrjName)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PbSearchIcon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PcBlackDis)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PbBlueDes)).BeginInit();
            this.SuspendLayout();
            // 
            // MyTasksPanel
            // 
            this.MyTasksPanel.AutoScroll = true;
            this.MyTasksPanel.BackColor = System.Drawing.Color.Transparent;
            this.MyTasksPanel.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.MyTasksPanel.Location = new System.Drawing.Point(537, 306);
            this.MyTasksPanel.Name = "MyTasksPanel";
            this.MyTasksPanel.Size = new System.Drawing.Size(1123, 704);
            this.MyTasksPanel.TabIndex = 2;
            this.MyTasksPanel.WrapContents = false;
            // 
            // TbTaskInputText
            // 
            this.TbTaskInputText.BackColor = System.Drawing.Color.White;
            this.TbTaskInputText.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TbTaskInputText.Location = new System.Drawing.Point(537, 258);
            this.TbTaskInputText.MaxLength = 50;
            this.TbTaskInputText.Name = "TbTaskInputText";
            this.TbTaskInputText.Size = new System.Drawing.Size(981, 38);
            this.TbTaskInputText.TabIndex = 3;
            this.TbTaskInputText.TextChanged += new System.EventHandler(this.TbTaskInputText_TextChanged);
            // 
            // btnAddTask
            // 
            this.btnAddTask.AutoSize = true;
            this.btnAddTask.BackColor = System.Drawing.Color.Transparent;
            this.btnAddTask.FlatAppearance.BorderSize = 0;
            this.btnAddTask.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnAddTask.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.btnAddTask.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddTask.Font = new System.Drawing.Font("Helvetica Rounded", 65F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddTask.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.btnAddTask.Location = new System.Drawing.Point(1524, 167);
            this.btnAddTask.Name = "btnAddTask";
            this.btnAddTask.Size = new System.Drawing.Size(145, 123);
            this.btnAddTask.TabIndex = 4;
            this.btnAddTask.Text = " +";
            this.btnAddTask.UseVisualStyleBackColor = false;
            this.btnAddTask.Click += new System.EventHandler(this.AddTask_Click);
            this.btnAddTask.MouseLeave += new System.EventHandler(this.OnUnHoverAumationFont);
            this.btnAddTask.MouseHover += new System.EventHandler(this.OnHoverAnimatinFont);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.White;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(1469, 266);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(40, 24);
            this.label1.TabIndex = 5;
            this.label1.Text = "/ 50";
            // 
            // TpTaskTextLenght
            // 
            this.TpTaskTextLenght.AutoSize = true;
            this.TpTaskTextLenght.BackColor = System.Drawing.Color.White;
            this.TpTaskTextLenght.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TpTaskTextLenght.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.TpTaskTextLenght.Location = new System.Drawing.Point(1443, 266);
            this.TpTaskTextLenght.Name = "TpTaskTextLenght";
            this.TpTaskTextLenght.Size = new System.Drawing.Size(20, 24);
            this.TpTaskTextLenght.TabIndex = 6;
            this.TpTaskTextLenght.Text = "0";
            // 
            // MyTaskTagsPanel
            // 
            this.MyTaskTagsPanel.AutoScroll = true;
            this.MyTaskTagsPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.MyTaskTagsPanel.Location = new System.Drawing.Point(-6, 167);
            this.MyTaskTagsPanel.Name = "MyTaskTagsPanel";
            this.MyTaskTagsPanel.Size = new System.Drawing.Size(359, 866);
            this.MyTaskTagsPanel.TabIndex = 8;
            // 
            // TpTagName
            // 
            this.TpTagName.AutoSize = true;
            this.TpTagName.Font = new System.Drawing.Font("Ink Free", 47.99999F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TpTagName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.TpTagName.Location = new System.Drawing.Point(531, 40);
            this.TpTagName.Name = "TpTagName";
            this.TpTagName.Size = new System.Drawing.Size(293, 79);
            this.TpTagName.TabIndex = 0;
            this.TpTagName.Text = "All Tasks";
            // 
            // tbSearch
            // 
            this.tbSearch.Font = new System.Drawing.Font("Helvetica", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbSearch.Location = new System.Drawing.Point(537, 164);
            this.tbSearch.MaxLength = 60;
            this.tbSearch.Name = "tbSearch";
            this.tbSearch.Size = new System.Drawing.Size(981, 42);
            this.tbSearch.TabIndex = 9;
            this.tbSearch.TextChanged += new System.EventHandler(this.tbSearch_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Ink Free", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label2.Location = new System.Drawing.Point(537, 121);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(126, 43);
            this.label2.TabIndex = 10;
            this.label2.Text = "Search";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Ink Free", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label3.Location = new System.Drawing.Point(537, 209);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(233, 43);
            this.label3.TabIndex = 13;
            this.label3.Text = "Add new task";
            // 
            // LpDate
            // 
            this.LpDate.AutoSize = true;
            this.LpDate.Font = new System.Drawing.Font("Ink Free", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LpDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.LpDate.Location = new System.Drawing.Point(1459, 55);
            this.LpDate.Name = "LpDate";
            this.LpDate.Size = new System.Drawing.Size(150, 39);
            this.LpDate.TabIndex = 14;
            this.LpDate.Text = "All Tasks";
            this.LpDate.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // TpTodayIs
            // 
            this.TpTodayIs.AutoSize = true;
            this.TpTodayIs.Font = new System.Drawing.Font("Helvetica Rounded", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TpTodayIs.ForeColor = System.Drawing.Color.Black;
            this.TpTodayIs.Location = new System.Drawing.Point(1470, 16);
            this.TpTodayIs.Name = "TpTodayIs";
            this.TpTodayIs.Size = new System.Drawing.Size(161, 38);
            this.TpTodayIs.TabIndex = 15;
            this.TpTodayIs.Text = "Today Is:";
            // 
            // TpProgramNae
            // 
            this.TpProgramNae.AutoSize = true;
            this.TpProgramNae.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.TpProgramNae.Font = new System.Drawing.Font("Segoe Print", 35F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TpProgramNae.ForeColor = System.Drawing.Color.White;
            this.TpProgramNae.Location = new System.Drawing.Point(84, 16);
            this.TpProgramNae.Name = "TpProgramNae";
            this.TpProgramNae.Size = new System.Drawing.Size(269, 84);
            this.TpProgramNae.TabIndex = 33;
            this.TpProgramNae.Text = "Task Flow";
            // 
            // TpPeogramDes
            // 
            this.TpPeogramDes.AutoSize = true;
            this.TpPeogramDes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.TpPeogramDes.Font = new System.Drawing.Font("Segoe Print", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TpPeogramDes.ForeColor = System.Drawing.Color.DarkGray;
            this.TpPeogramDes.Location = new System.Drawing.Point(12, 100);
            this.TpPeogramDes.Name = "TpPeogramDes";
            this.TpPeogramDes.Size = new System.Drawing.Size(313, 43);
            this.TpPeogramDes.TabIndex = 34;
            this.TpPeogramDes.Text = "Simplifying Productivity";
            // 
            // btnSettings
            // 
            this.btnSettings.AutoSize = true;
            this.btnSettings.BackgroundImage = global::ToDoList.Properties.Resources.SettingBtn;
            this.btnSettings.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnSettings.FlatAppearance.BorderSize = 0;
            this.btnSettings.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnSettings.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.btnSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSettings.Location = new System.Drawing.Point(1232, 213);
            this.btnSettings.Name = "btnSettings";
            this.btnSettings.Size = new System.Drawing.Size(51, 39);
            this.btnSettings.TabIndex = 37;
            this.btnSettings.UseVisualStyleBackColor = true;
            this.btnSettings.Click += new System.EventHandler(this.OpenSettings);
            this.btnSettings.MouseLeave += new System.EventHandler(this.btnSelectAll_MouseLeave);
            this.btnSettings.MouseHover += new System.EventHandler(this.OnHoverButtons);
            // 
            // PbIcon
            // 
            this.PbIcon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.PbIcon.Image = global::ToDoList.Properties.Resources.TaskFlowIcon;
            this.PbIcon.Location = new System.Drawing.Point(12, 12);
            this.PbIcon.Name = "PbIcon";
            this.PbIcon.Size = new System.Drawing.Size(78, 93);
            this.PbIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.PbIcon.TabIndex = 35;
            this.PbIcon.TabStop = false;
            // 
            // PbIconPerpelEffect
            // 
            this.PbIconPerpelEffect.Image = global::ToDoList.Properties.Resources.Designer_Studio_effects_vi3d12s3__20_;
            this.PbIconPerpelEffect.Location = new System.Drawing.Point(-6, 0);
            this.PbIconPerpelEffect.Name = "PbIconPerpelEffect";
            this.PbIconPerpelEffect.Size = new System.Drawing.Size(359, 170);
            this.PbIconPerpelEffect.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.PbIconPerpelEffect.TabIndex = 36;
            this.PbIconPerpelEffect.TabStop = false;
            // 
            // PbIconPrjName
            // 
            this.PbIconPrjName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.PbIconPrjName.Location = new System.Drawing.Point(-6, 0);
            this.PbIconPrjName.Name = "PbIconPrjName";
            this.PbIconPrjName.Size = new System.Drawing.Size(359, 170);
            this.PbIconPrjName.TabIndex = 32;
            this.PbIconPrjName.TabStop = false;
            // 
            // btnCancel
            // 
            this.btnCancel.BackgroundImage = global::ToDoList.Properties.Resources._3dWhite;
            this.btnCancel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnCancel.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.btnCancel.Location = new System.Drawing.Point(1411, 207);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(107, 56);
            this.btnCancel.TabIndex = 31;
            this.btnCancel.Text = "Delete";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnDelete_Click);
            this.btnCancel.MouseLeave += new System.EventHandler(this.btnDelete_MouseLeave);
            this.btnCancel.MouseHover += new System.EventHandler(this.OnHoverButtons);
            // 
            // btnSelectAll
            // 
            this.btnSelectAll.BackgroundImage = global::ToDoList.Properties.Resources._3dBlue;
            this.btnSelectAll.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnSelectAll.FlatAppearance.BorderSize = 0;
            this.btnSelectAll.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnSelectAll.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.btnSelectAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSelectAll.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSelectAll.ForeColor = System.Drawing.Color.White;
            this.btnSelectAll.Location = new System.Drawing.Point(1289, 207);
            this.btnSelectAll.Name = "btnSelectAll";
            this.btnSelectAll.Size = new System.Drawing.Size(107, 56);
            this.btnSelectAll.TabIndex = 26;
            this.btnSelectAll.Text = "Select All";
            this.btnSelectAll.UseVisualStyleBackColor = true;
            this.btnSelectAll.Click += new System.EventHandler(this.btlSelectAll_Click);
            this.btnSelectAll.MouseLeave += new System.EventHandler(this.btnSelectAll_MouseLeave);
            this.btnSelectAll.MouseHover += new System.EventHandler(this.OnHoverButtons);
            // 
            // PbSearchIcon
            // 
            this.PbSearchIcon.BackColor = System.Drawing.Color.White;
            this.PbSearchIcon.Image = global::ToDoList.Properties.Resources.SearchIcon;
            this.PbSearchIcon.Location = new System.Drawing.Point(1477, 167);
            this.PbSearchIcon.Name = "PbSearchIcon";
            this.PbSearchIcon.Size = new System.Drawing.Size(32, 34);
            this.PbSearchIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.PbSearchIcon.TabIndex = 23;
            this.PbSearchIcon.TabStop = false;
            // 
            // pictureBox4
            // 
            this.pictureBox4.Image = global::ToDoList.Properties.Resources._1Designer_Studio_effects_vid1__55_;
            this.pictureBox4.Location = new System.Drawing.Point(300, 712);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Size = new System.Drawing.Size(225, 466);
            this.pictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox4.TabIndex = 20;
            this.pictureBox4.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::ToDoList.Properties.Resources._1Designer_Studio_effects_vid1__55_;
            this.pictureBox2.Location = new System.Drawing.Point(300, -29);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(225, 750);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 21;
            this.pictureBox2.TabStop = false;
            // 
            // PcBlackDis
            // 
            this.PcBlackDis.Image = global::ToDoList.Properties.Resources.Grey;
            this.PcBlackDis.Location = new System.Drawing.Point(817, -118);
            this.PcBlackDis.Name = "PcBlackDis";
            this.PcBlackDis.Size = new System.Drawing.Size(303, 370);
            this.PcBlackDis.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.PcBlackDis.TabIndex = 19;
            this.PcBlackDis.TabStop = false;
            // 
            // PbBlueDes
            // 
            this.PbBlueDes.Image = global::ToDoList.Properties.Resources.Designer_Studio_effects_vi3d123__20_;
            this.PbBlueDes.Location = new System.Drawing.Point(523, -174);
            this.PbBlueDes.Name = "PbBlueDes";
            this.PbBlueDes.Size = new System.Drawing.Size(1477, 474);
            this.PbBlueDes.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.PbBlueDes.TabIndex = 22;
            this.PbBlueDes.TabStop = false;
            // 
            // frmMainProgramForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(1672, 1022);
            this.Controls.Add(this.btnSettings);
            this.Controls.Add(this.TpTodayIs);
            this.Controls.Add(this.LpDate);
            this.Controls.Add(this.TpPeogramDes);
            this.Controls.Add(this.PbIcon);
            this.Controls.Add(this.TpProgramNae);
            this.Controls.Add(this.PbIconPerpelEffect);
            this.Controls.Add(this.PbIconPrjName);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.TpTaskTextLenght);
            this.Controls.Add(this.TbTaskInputText);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSelectAll);
            this.Controls.Add(this.PbSearchIcon);
            this.Controls.Add(this.MyTaskTagsPanel);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.tbSearch);
            this.Controls.Add(this.TpTagName);
            this.Controls.Add(this.MyTasksPanel);
            this.Controls.Add(this.btnAddTask);
            this.Controls.Add(this.pictureBox4);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.PcBlackDis);
            this.Controls.Add(this.PbBlueDes);
            this.Name = "frmMainProgramForm";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.PbIcon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PbIconPerpelEffect)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PbIconPrjName)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PbSearchIcon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PcBlackDis)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PbBlueDes)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnAddTask;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label TpTaskTextLenght;
        public System.Windows.Forms.TextBox TbTaskInputText;
        public System.Windows.Forms.FlowLayoutPanel MyTasksPanel;
        public System.Windows.Forms.Label TpTagName;
        private System.Windows.Forms.TextBox tbSearch;
        public System.Windows.Forms.Label label2;
        public System.Windows.Forms.Label label3;
        public System.Windows.Forms.Label LpDate;
        public System.Windows.Forms.Label TpTodayIs;
        private System.Windows.Forms.PictureBox PcBlackDis;
        private System.Windows.Forms.PictureBox pictureBox4;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.PictureBox PbBlueDes;
        private System.Windows.Forms.PictureBox PbSearchIcon;
        private System.Windows.Forms.Button btnSelectAll;
        private System.Windows.Forms.Button btnCancel;
        public System.Windows.Forms.FlowLayoutPanel MyTaskTagsPanel;
        private System.Windows.Forms.PictureBox PbIconPrjName;
        private System.Windows.Forms.Label TpProgramNae;
        private System.Windows.Forms.Label TpPeogramDes;
        private System.Windows.Forms.PictureBox PbIcon;
        private System.Windows.Forms.PictureBox PbIconPerpelEffect;
        private System.Windows.Forms.Button btnSettings;
    }
}

