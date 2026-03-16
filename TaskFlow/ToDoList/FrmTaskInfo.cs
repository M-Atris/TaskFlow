using Animations;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace ToDoList
{
    public partial class FrmAddTask : Form
    {
        public FrmAddTask(string TaskText, frmMainProgramForm MainForm)
        {
            InitializeComponent();
            _TaskText = TaskText;
            _MianForm = MainForm;
            AdjusImagesParent();
        }

        public frmMainProgramForm _MianForm;
        public string _TaskText;

        void AdjusImagesParent()
        {
            clsAnimation.Transparent(btnAddTask, PbPurpppleEffect);
            clsAnimation.Transparent(btnCancel, PbPurpppleEffect);
            clsAnimation.Transparent(PbCurrentPic, PbPurpppleEffect);
            clsAnimation.Transparent(TpTaskImage, PbPurpppleEffect);
            clsAnimation.Transparent(FpImages, PbPurpppleEffect);
        }

        private void FrmTaskInfo_Load(object sender, EventArgs e)
        {
            TbTaskInputText.Text= _TaskText;
            TbTaskType.Text = cbTypeSelect.Text;

            

        }

        private void TbTaskInputText_TextChanged(object sender, EventArgs e)
        {
            TpTaskTextLenght.Text = TbTaskInputText.Text.Length.ToString() ;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            TpTaskTypeTextLenght.Text = TbTaskType.Text.Length.ToString() ;
        }


        void OpenForm()
        {
            this.Hide();

            _MianForm.CreatNewTask(TbTaskInputText.Text, TbTaskType.Text, DatePicker.Value);

        }



        ////////////////Date//////////////////////////////
        private void rbTomorow_CheckedChanged(object sender, EventArgs e)
        {
            if(rdTomorow.Checked)
            {
                DatePicker.Value = DateTime.Now.AddDays(1);

            }
            DatePicker.Enabled = false;

        }

        private void rdToday_CheckedChanged(object sender, EventArgs e)
        {
            if (rdToday.Checked)
            {
                DatePicker.Value = DateTime.Now;
            }
            DatePicker.Enabled = false;

        }

        private void rdCustom_CheckedChanged(object sender, EventArgs e)
        {
            if( rdCustom.Checked)
            {
                DatePicker.Enabled = true;
            }
        }

        /////////////////////////////////////////////////////





        private void FrmTaskInfo_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;  
            this.Hide();
        }

        private void btnAddTask_Click(object sender, EventArgs e)
        {
            if (TbTaskType.Text != "" && TbTaskInputText.Text != "")
            {
                CheckCbItemsToAddNewItem();
                OpenForm();

            }
            else
            {
                MessageBox.Show("Please Fill The Task", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        public void SetTaskInput(string text)
        {
            _TaskText = text;   
            TbTaskInputText.Text = _TaskText;

        }

        private void ChangeImageClick(object sender, EventArgs e)
        {
            PbCurrentPic.Image = ((RadioButton)sender).BackgroundImage;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Hide();

        }

        private void cbTypeSelect_SelectedIndexChanged(object sender, EventArgs e)
        {
            TbTaskType.Text = cbTypeSelect.Text;
        }

        void CheckCbItemsToAddNewItem()
        {
            if (!cbTypeSelect.Items.Contains(TbTaskType.Text))
            {
                cbTypeSelect.Items.Add(TbTaskType.Text);
                cbTypeSelect.Text = TbTaskType.Text;
                _MianForm.CreatNewTag(TbTaskType.Text, PbCurrentPic.Image);
                return;
            }
        }









        //////////////////Aniamtions//////////////////////

        private void OnHoverButtos(object sender, EventArgs e)
        {
            Animations.clsAnimation.ChangeColorAndOnHovAnimation(sender, e, Color.Gray, 10);
        }
        private void btnCancel_MouseLeave(object sender, EventArgs e)
        {
            Animations.clsAnimation.ChangeColorAndOnUnHovAnimation(sender, e, Color.FromArgb(44, 62, 80), 10);

        }

        private void btnAddTask_MouseLeave(object sender, EventArgs e)
        {
            Animations.clsAnimation.ChangeColorAndOnUnHovAnimation(sender, e, Color.White, 10);

        }

        private void radioButton3_MouseHover(object sender, EventArgs e)
        {
            Animations.clsAnimation.AnimationOnHover(sender, e,3);
        }

        private void radioButton3_MouseLeave(object sender, EventArgs e)
        {
            Animations.clsAnimation.AnimationOnUnHover(sender, e,3);

        }


        /////////////////////////////////////////////

    }
}
