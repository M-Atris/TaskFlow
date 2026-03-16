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

namespace ToDoList.Resources
{
    public partial class frmInfoBtn : Form
    {
        public frmInfoBtn()
        {
            InitializeComponent();
            AdjusImagesParent();

        }

        FlowLayoutPanel MyTaskTagsPanel;

        void AdjusImagesParent()
        {
            clsAnimation.Transparent(PbWhiteEffect, PbPurpppleEffect);
            clsAnimation.Transparent(PbCurrentPic, PbPurpppleEffect);
            clsAnimation.Transparent(LpImage, PbPurpppleEffect);
            clsAnimation.Transparent(lpTaskType, PbPurpppleEffect);
            clsAnimation.Transparent(btnCancel, PbPurpppleEffect);
        }

        void LoadTagImage(string TagName)
        {

            foreach (FlowLayoutPanel fp in MyTaskTagsPanel.Controls)
            {
               Button btn = fp.Controls.OfType<Button>().FirstOrDefault();

                if(btn != null && btn.Text == TagName)
                {
                   PictureBox pb = fp.Controls.OfType<PictureBox>().FirstOrDefault();
                    if(pb != null)
                    {
                        PbCurrentPic.Image = pb.Image;
                        return;
                    }
                }
                



            }
        }

        public void GetInfo(FlowLayoutPanel ParentPanel,List <string> TagsList,DateTime Date,FlowLayoutPanel TagsPanel)
        {

            MyTaskTagsPanel = TagsPanel;


            //Get Tags List In ComboBox
            if (TagsList.Count != cbTypeSelect.Items.Count)
            {
                cbTypeSelect.Items.Clear();
                for (int i = 0; i < TagsList.Count; i++)
                {
                    cbTypeSelect.Items.Add(TagsList[i]);
                }
            }

            foreach (Control c in ParentPanel.Controls)
            {
                if (c is Label lp)
                {
                    if (lp.Tag.ToString() == "Task")
                        TbTaskInputText.Text = lp.Text;
                    else if (lp.Tag.ToString() == "Tag")
                    {
                        TbTaskType.Text = lp.Text;
                        cbTypeSelect.Text = lp.Text;

                        LoadTagImage(TbTaskType.Text);

                        break;
                    }
                   
                }

                

            }
            //if (c is PictureBox pb)
            //{
            //    PbCurrentPic.Image = pb.Image;
            //}


            TpDate.Text = Date.ToShortDateString(); 
            this.ShowDialog();


        }



        ///////////////////Aniamtions///////////////////////////////

        private void btnCancel_MouseHover(object sender, EventArgs e)
        {
            clsAnimation.ChangeColorAndOnHovAnimation(sender, e, Color.Gray, 5);
        }

        private void btnCancel_MouseLeave(object sender, EventArgs e)
        {
            clsAnimation.ChangeColorAndOnUnHovAnimation(sender, e, Color.FromArgb(44, 62, 80), 5);

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Hide();
        }



        /////////////////////////////////////////////////////

    }
}
