using Animations;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ToDoList.Properties;
using ToDoList.Resources;


namespace ToDoList
{
    public partial class frmMainProgramForm : Form
    {
        public frmMainProgramForm()
        {
            InitializeComponent();
            _Tasks = new clsTasks(MyTasksPanel, this);
            _Tags = new clsTags(MyTaskTagsPanel,this);
        }

        clsTasks _Tasks ;
        clsTags _Tags ;

        public List<string> _TagsList = new List<string>();

        FrmAddTask _frmTaskInfo;
        public frmInfoBtn _frmInfoBtn = new frmInfoBtn();

        protected struct User
        {
            public string Username;
            public string Password;
            public string email;
            public Image img;
        }

        User DeffultUser = new User();
        //__________________________________________________________________//

        DateTime _Date = new DateTime();

        ////////////////OnLoad//////////////////////////////////////////

        public void SetUser(string username, string password,string email,Image img)
        {
            DeffultUser.Username = username;
            DeffultUser.Password = password;
            DeffultUser.email = email;
            DeffultUser.img = img;
        }

        void AdjusImagesParent()
        {
            clsAnimation.Transparent(btnAddTask, PbBlueDes);
            clsAnimation.Transparent(TpTodayIs, PbBlueDes);
            clsAnimation.Transparent(LpDate, PbBlueDes);
            clsAnimation.Transparent(btnCancel, PbBlueDes);
            clsAnimation.Transparent(btnSelectAll, PbBlueDes);
            clsAnimation.Transparent(PcBlackDis, PbBlueDes);
            clsAnimation.Transparent(TpTagName, PbBlueDes);
            clsAnimation.Transparent(btnSettings, PbBlueDes);


            clsAnimation.Transparent(PbIconPerpelEffect, PbIconPrjName);
            clsAnimation.Transparent(PbIcon, PbIconPerpelEffect);
            clsAnimation.Transparent(TpPeogramDes, PbIconPerpelEffect);
            clsAnimation.Transparent(TpProgramNae, PbIconPerpelEffect);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            AdjusImagesParent();

            _Date = DateTime.Now;


            // Work Tasks
            MyTasksPanel = _Tasks.AddNewTask("Finish UI design for task manager", "Work", TpTagName.Text, _Date);
            MyTasksPanel = _Tasks.AddNewTask("Fix tag filtering bug", "Work", TpTagName.Text, _Date);
            MyTasksPanel = _Tasks.AddNewTask("Test hover animation on buttons", "Work", TpTagName.Text, _Date);

            // Personal Tasks
            MyTasksPanel = _Tasks.AddNewTask("Go to the gym", "Personal", TpTagName.Text, _Date);
            MyTasksPanel = _Tasks.AddNewTask("Read 20 pages of a book", "Personal", TpTagName.Text, _Date);
            MyTasksPanel = _Tasks.AddNewTask("Call a friend", "Personal", TpTagName.Text, _Date);

            // Home Tasks
            MyTasksPanel = _Tasks.AddNewTask("Clean the room", "Home", TpTagName.Text, _Date);
            MyTasksPanel = _Tasks.AddNewTask("Organize the desk", "Home", TpTagName.Text, _Date);
            MyTasksPanel = _Tasks.AddNewTask("Buy groceries", "Home", TpTagName.Text, _Date);

            MyTaskTagsPanel = _Tags.AddNewTag("All Tasks",Properties.Resources.All_Tasks);
            MyTaskTagsPanel = _Tags.AddNewTag("Work", Properties.Resources.Work);
            MyTaskTagsPanel = _Tags.AddNewTag("Personal", Properties.Resources.Personal);
            MyTaskTagsPanel = _Tags.AddNewTag("Home", Properties.Resources.Home__1_);
            MyTaskTagsPanel = _Tags.AddNewTag("Completed", Properties.Resources.Complete);


            _Tags.LoadTasks(MyTasksPanel);

            _TagsList = _Tags.LoadTagsList();
            LpDate.Text = DateTime.Now.ToShortDateString();


        }

        //////////////////////////////////////////////////////////////////


        /////////////////////Main Methods////////////////////////////////

        public void CreatNewTask(string TaskText, string TaskTagText,DateTime Date)
        {
            MyTasksPanel = _Tasks.AddNewTask(TaskText, TaskTagText, TpTagName.Text, Date);

        }

        public void CreatNewTag(string TaskTagText,Image img)
        {
            MyTaskTagsPanel = _Tags.AddNewTag(TaskTagText, img);


        }

        private void tbSearch_TextChanged(object sender, EventArgs e)
        {
            _Tasks.Search(tbSearch.Text);
        }

        private void AddTask_Click(object sender, EventArgs e)
        {
            if (_frmTaskInfo == null)
            {
                _frmTaskInfo = new FrmAddTask(TbTaskInputText.Text, this);

            }
            _frmTaskInfo.SetTaskInput(TbTaskInputText.Text);
            _frmTaskInfo.ShowDialog();

        }


        ///////////////////////////////////////////////////////////


        private void TbTaskInputText_TextChanged(object sender, EventArgs e)
        {
            TpTaskTextLenght.Text = TbTaskInputText.Text.Length.ToString();
        }

        public void EmptySearchBar()
        {
            tbSearch.Text = "";
        }

        private void OnHoverAnimatinFont(object sender, EventArgs e)
        {
            clsAnimation.ChangeFontsSizeUp(sender, e,10);
        }
        private void OnUnHoverAumationFont(object sender, EventArgs e)
        {
            clsAnimation.ChangeFontsSizeDown(sender, e,10);


        }

        public void SaveSettingChanges(string username, string pass, string email, Image img)
        {
            DeffultUser.Username = username;
            DeffultUser.Password = pass;
            DeffultUser.email = email;
            DeffultUser.img = img;
        }


        ////////////////////SelectionMethods///////////////////////////////////////
        private void btlSelectAll_Click(object sender, EventArgs e)
        {
            if(btnSelectAll.Text == "Un Select")
            {
                _Tasks.UnSeleactAll();
                btnSelectAll.Text = "Select All";
            }
            else if(MyTasksPanel.Controls.Count > 0)
            {
                _Tasks.SeleactAll();
                btnSelectAll.Text = "Un Select";
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (btnSelectAll.Text == "Un Select")
            {
                btnSelectAll.Text = "Select All";
            }
            _Tasks.DeleteSelectedTasks();

        }

        public void CheckSelactButtonText()
        {
            if (btnSelectAll.Text == "Un Select")
            {
                btnSelectAll.Text = "Select All";
            }

        }

        private void OpenSettings(object sender, EventArgs e)
        {
            FrmSettings frm = new FrmSettings(DeffultUser.Username, DeffultUser.Password, DeffultUser.email, DeffultUser.img, this);
            frm.ShowDialog();
        }


        ////////////////////SelectionMethods Aniamtions///////////////////////////////////////

        private void OnHoverButtons(object sender, EventArgs e)
        {
            clsAnimation.ChangeColorAndOnHovAnimation(sender, e, Color.Gray, 5);
        }

        private void btnDelete_MouseLeave(object sender, EventArgs e)
        {
            Animations.clsAnimation.ChangeColorAndOnUnHovAnimation(sender, e, Color.FromArgb(44, 62, 80), 5);

        }

        private void btnSelectAll_MouseLeave(object sender, EventArgs e)
        {
            Animations.clsAnimation.ChangeColorAndOnUnHovAnimation(sender, e, Color.White, 5);

        }


        /////////////////////////////////////////////////////////////////////////




    }
}
