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

namespace ToDoList
{
    public partial class FrmSettings : Form
    {
        public FrmSettings(string username,string pass,string email,Image img,frmMainProgramForm frm)
        {
            InitializeComponent();
            AdjusImagesParent();

            _UserName = username;
            _Pass = pass;
            _Email = email;
            _img = img;
            MainFrm = frm;
            LoadInfo();
        }

        string _UserName;
        string _Pass;
        string _Email;
        Image _img;
        frmMainProgramForm MainFrm;
        void AdjusImagesParent()
        {
            clsAnimation.Transparent(PbIcon, PbBlueDes);
            clsAnimation.Transparent(TpProgramNae, PbBlueDes);
            clsAnimation.Transparent(TpSettings, PbBlueDes);
            clsAnimation.Transparent(FpImages, PbInfoBackground);

            clsAnimation.Transparent(btnCancel, PbInfoBackground);
            clsAnimation.Transparent(btnSaveChangs, PbInfoBackground);

            clsAnimation.Transparent(LpPass, PbInfoBackground);
            clsAnimation.Transparent(TpUserName, PbInfoBackground);
            clsAnimation.Transparent(TpChangeAvatar, PbInfoBackground);
            clsAnimation.Transparent(LpEmail, PbInfoBackground);
            clsAnimation.Transparent(TpRegLine1, PbInfoBackground);



            clsAnimation.Transparent(PbUserPic, PbInfoBackground);
            clsAnimation.Transparent(PbLock, PbInfoBackground);
            clsAnimation.Transparent(PbEmail, PbInfoBackground);
            clsAnimation.Transparent(PbAvatars, PbInfoBackground);
            clsAnimation.Transparent(PbPfp, PbInfoBackground);
            clsAnimation.Transparent(btnShowOrHid, PbInfoBackground);
        }

        void LoadInfo()
        {
            PbUserPic.Image = _img;
            TbEmail.Text = _Email;
            TbPass.Text = _Pass;
            TbUsername.Text = _UserName;




        }

        private void FrmSettings_Load(object sender, EventArgs e)
        {

        }


        private void button1_Click(object sender, EventArgs e)
        {
            if (TbPass.PasswordChar == '*')
            {
                TbPass.PasswordChar = '\0';
                btnShowOrHid.BackgroundImage = Properties.Resources.Hiddin;
            }
            else
            {
                TbPass.PasswordChar = '*';
                btnShowOrHid.BackgroundImage = Properties.Resources.See;

            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void OnImageClick(object sender, EventArgs e)
        {
            _img = ((RadioButton)sender).BackgroundImage;
        }

        private void btnSaveChangs_Click(object sender, EventArgs e)
        {
            MainFrm.SaveSettingChanges(TbUsername.Text, TbPass.Text, TbEmail.Text, _img);
            Close();

        }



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

        private void image_MouseHover(object sender, EventArgs e)
        {
            Animations.clsAnimation.AnimationOnHover(sender, e, 3);
        }

        private void image_MouseLeave(object sender, EventArgs e)
        {
            Animations.clsAnimation.AnimationOnUnHover(sender, e, 3);

        }

    }
}
