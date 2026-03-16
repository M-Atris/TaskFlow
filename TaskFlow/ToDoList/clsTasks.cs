using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ToDoList.Properties;
using Animations;

namespace ToDoList
{
    public class clsTasks : clsAnimation
    {

        Font _TaskFont = new Font("Helvetica Rounded", 16, FontStyle.Regular);
        Font _TaskBtnFont = new Font("VIP Hala Bold", 25, FontStyle.Regular);

        byte TasksCount = 0;

        public FlowLayoutPanel _MyTasksPanel = new FlowLayoutPanel();
        frmMainProgramForm _FrmMainProgram;


        /////////////////////////////////////////////////

        public clsTasks(FlowLayoutPanel flowLayoutPanel, frmMainProgramForm frmMain)
        {
            _MyTasksPanel = flowLayoutPanel;
            _FrmMainProgram = frmMain;

        }
        ///////////////////////////////////



        ////////New Task//////////////////////
        Button AddInfoButton()
        {
            Button TpTaskBtn = new Button();
            TpTaskBtn.Text = "...";
            TpTaskBtn.Font = _TaskBtnFont;
            //TpTaskBtn.BackColor = Color.Gray;
            TpTaskBtn.ForeColor = Color.Gray;
            TpTaskBtn.Margin = new Padding(50, 15, 8, 0);
            //TpTaskBtn.AutoSize = true;
            TpTaskBtn.Size = new Size(70, 70);

            TpTaskBtn.FlatStyle = FlatStyle.Flat;
            TpTaskBtn.FlatAppearance.BorderSize = 0;

            TpTaskBtn.FlatAppearance.MouseOverBackColor = Color.Transparent;
            TpTaskBtn.FlatAppearance.MouseDownBackColor = Color.Transparent;

            TpTaskBtn.MouseHover += (s, e) => clsAnimation.AnimationOnHover(s, e, 5);
            TpTaskBtn.MouseLeave += (s, e) => clsAnimation.AnimationOnUnHover(s, e, 5);

            TpTaskBtn.Click += InfoBtn_Event;


            return TpTaskBtn;

        }
        CheckBox AddCheckButton()
        {
            CheckBox chkBtn = new CheckBox();
            chkBtn.BackColor = Color.Transparent;
            chkBtn.FlatStyle = FlatStyle.Flat;

            chkBtn.FlatAppearance.MouseOverBackColor = Color.Transparent;
            chkBtn.FlatAppearance.MouseDownBackColor = Color.Transparent;
            chkBtn.FlatAppearance.BorderSize = 0;

            chkBtn.Appearance = Appearance.Button;

            chkBtn.BackgroundImageLayout = ImageLayout.Zoom;
            chkBtn.BackgroundImage = Properties.Resources._01_RightBox_Un;

            chkBtn.Size = new Size(40, 40);
            chkBtn.Margin = new Padding(30, 40, 8, 20);

            //عشان اقدر اعمله ريموف بعد كدا

            chkBtn.Checked = false;

            //Aplly Animations
            chkBtn.MouseHover += (s, e) => clsAnimation.AnimationOnHover(s, e, 3);
            chkBtn.MouseLeave += (s, e) => clsAnimation.AnimationOnUnHover(s, e, 3);

            //on click
            chkBtn.Click += CheckBtn_Event;

            return chkBtn;
        }
        Label AddTagLabel(string TagText)
        {
            Label TpTaskTag = new Label();
            TpTaskTag.Text = TagText;
            TpTaskTag.Font = _TaskFont;
            TpTaskTag.Margin = new Padding(3, 30, 8, 0);
            //TpTaskTag.AutoSize = true;
            TpTaskTag.Size = new Size(130, 55);
            TpTaskTag.TextAlign = ContentAlignment.MiddleCenter;

            TpTaskTag.Tag = "Tag";

            TpTaskTag.ForeColor = Color.FromArgb(44, 62, 80);
            //TpTaskTag.BackColor = Color.IndianRed;

            return TpTaskTag;
        }
        Label AddTaskLabel(string Text)
        {
            Label TpTaskText = new Label();
            TpTaskText.Text = Text;
            TpTaskText.Font = _TaskFont;
            TpTaskText.Margin = new Padding(3, 45, 8, 0);
            TpTaskText.Size = new Size(700, 55);

            TpTaskText.Tag = "Task";





            return TpTaskText;
        }
        Label AddMoreInfo(string TagText)
        {
            Label Info = new Label();
            Info.Visible = false;
            Info.Tag = TagText;

            //عشان اخزن التاج مرا كمان عشان لو عملتله كومبليت

            return Info;
        }
        FlowLayoutPanel CreateMainTaskPanel()
        {
            FlowLayoutPanel TaskPanel = new FlowLayoutPanel();

            TaskPanel.Size = new Size(1095, 130);
            TaskPanel.BackColor = Color.Transparent;
            TaskPanel.Margin = new Padding(5, 0, 5, 0);
            TaskPanel.BackgroundImage = Properties.Resources._02_For_Panel;
            TaskPanel.BackgroundImageLayout = ImageLayout.Stretch;


            return TaskPanel;
        }
        FlowLayoutPanel NewTask(string TaskText, string TagText, DateTime Date)
        {
            FlowLayoutPanel TaskPanel = CreateMainTaskPanel();

            TaskPanel.Controls.Add(AddCheckButton());
            TaskPanel.Controls.Add(AddTaskLabel(TaskText));
            TaskPanel.Controls.Add(AddTagLabel(TagText));
            TaskPanel.Controls.Add(AddMoreInfo(TagText));
            TaskPanel.Controls.Add(AddInfoButton());
            TaskPanel.Tag = Date;




            return TaskPanel;
        }

        //--------------------------------------------------------------

        public FlowLayoutPanel AddNewTask(string TaskText, string TagText, string CurrentTag, DateTime Date)
        {
            TasksCount++;
            FlowLayoutPanel New_Task = NewTask(TaskText, TagText, Date);

            _MyTasksPanel.Controls.Add(New_Task);

            //اتاكد اخليها تبان ولا لا , حسب الفلتر اللي هي عليه
            if (CurrentTag != "All Tasks" && TagText != CurrentTag)
            {
                New_Task.Visible = false;
            }

            return _MyTasksPanel;

        }


        void CheckMainPrograbSelectAllButton()
        {
            bool AnyChecked = false;

            foreach (FlowLayoutPanel fl in _MyTasksPanel.Controls)
            {
                foreach (Control ctrl in fl.Controls)
                {
                    if (ctrl is CheckBox chk && chk.Checked)
                    {
                        AnyChecked = true;
                        break;
                    }
                }

                if (AnyChecked)
                    break;
            }

            if (!AnyChecked)
                _FrmMainProgram.CheckSelactButtonText();

        }

        void RemoveTask(CheckBox chk)
        {

            Label _Label = null;
            string OriganlTag = null;
            byte TempNum = 0;

            foreach (Control c in chk.Parent.Controls)
            {

                if (c is Label lp)
                {
                    if (lp.Tag.ToString() == "Tag")
                    {
                        _Label = lp;
                    }
                    else if (lp.Tag.ToString() != "Task")
                    {
                        OriganlTag = lp.Tag.ToString();
                    }


                    if (chk.Checked)
                    {
                        //chk.Parent.BackColor = Color.Silver;
                        //chk.BackColor = Color.Silver;
                    }
                    else
                    {
                        //chk.Parent.BackColor = Color.White;
                        //chk.BackColor = Color.White;
                    }

                }

                CheckMainPrograbSelectAllButton();



            }

            if (_Label != null && OriganlTag != null)
            {
                _Label.Text = _Label.Text == "Completed" ? OriganlTag : "Completed";



                //هتختفي لو احنا مش في التاسكات كلها
                if (_FrmMainProgram.TpTagName.Text != "All Tasks")
                {
                    chk.Parent.Visible = false;
                }
            }

        }

        private void CheckBtn_Event(Object sender, EventArgs e)
        {
            CheckBox chk = (CheckBox)sender;

            if (chk.Checked)
            {
                chk.BackgroundImage = Properties.Resources._01_RightBox_true;
            }
            else
            {
                chk.BackgroundImage = Properties.Resources._01_RightBox_Un;
            }


            RemoveTask(chk);
        }

        private void InfoBtn_Event(Object sender, EventArgs e)
        {

            Button btn = (Button)sender;



            if (btn.Parent.Tag is DateTime taskDate)
                _FrmMainProgram._frmInfoBtn.GetInfo((FlowLayoutPanel)btn.Parent, _FrmMainProgram._TagsList, taskDate.Date,_FrmMainProgram.MyTaskTagsPanel); 
            else
                MessageBox.Show("مشكله في نداء فورم الملعمومات");


        }



        /////////Public/////////////////////////////////////////
        public void Search(string TaskText)
        {
            TaskText = TaskText.ToLower().Trim();
            foreach (FlowLayoutPanel Fp in _MyTasksPanel.Controls)
            {
                bool found = false;
                foreach (Control ctrl in Fp.Controls)
                {

                    if (ctrl is Label lp)
                    {
                        if (lp.Text.ToLower().Contains(TaskText))
                        {
                            found = true;
                            break;
                        }

                    }
                }

                Fp.Visible = TaskText == "" || found;

            }
        }

        public void SeleactAll()
        {
            foreach (FlowLayoutPanel fl in _MyTasksPanel.Controls)
            {
                foreach (Control ctrl in fl.Controls)
                {
                    if (ctrl is CheckBox chk && !chk.Checked)
                    {
                        
                        chk.Checked = true;
                        chk.BackgroundImage = Properties.Resources._01_RightBox_true;
                        RemoveTask(chk);
                    }

                }


            }
        }

        public void UnSeleactAll()
        {
            foreach (FlowLayoutPanel fl in _MyTasksPanel.Controls)
            {
                foreach (Control ctrl in fl.Controls)
                {
                    if (ctrl is CheckBox chk && chk.Checked)
                    {
                        chk.Checked = false;
                        chk.BackgroundImage = Properties.Resources._01_RightBox_Un;
                        RemoveTask(chk);

                    }

                }


            }
        }

        public FlowLayoutPanel DeleteSelectedTasks()
        {
            List<FlowLayoutPanel> PanelsToDelete = new List<FlowLayoutPanel>();

            foreach (FlowLayoutPanel fl in _MyTasksPanel.Controls)
            {
                foreach (Control ctrl in fl.Controls)
                {
                    if (ctrl is CheckBox chk && chk.Checked)
                    {
                        PanelsToDelete.Add(fl);
                        break;
                    }
                }
            }

            foreach (FlowLayoutPanel fl in PanelsToDelete)
            {
                _MyTasksPanel.Controls.Remove(fl);
                fl.Dispose();
            }

            return _MyTasksPanel;
        }

        ////////////////////////////////////////////////////////////
















    }
}
