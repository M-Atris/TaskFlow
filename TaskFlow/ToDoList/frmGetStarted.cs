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
    public partial class frmGetStarted : Form
    {
        public frmGetStarted()
        {
            InitializeComponent();
            img = Rd1Image.BackgroundImage;
            AdjusImagesParent();
        }

        Image img;

        void AdjusImagesParent()
        {
            clsAnimation.Transparent(ChkAgree, PbPurpppleEffect);
            clsAnimation.Transparent(LpTerm, PbPurpppleEffect);
            clsAnimation.Transparent(TpRegLine1, PbPurpppleEffect);
            clsAnimation.Transparent(TpRegi, PbPurpppleEffect);
            clsAnimation.Transparent(TpRegLine2, PbPurpppleEffect);
            clsAnimation.Transparent(PbGoogle, PbPurpppleEffect);
            clsAnimation.Transparent(PbApple, PbPurpppleEffect);
            clsAnimation.Transparent(btnCreatAcc, PbPurpppleEffect);




            clsAnimation.Transparent(TpCreatAnAccount, PbBlueDes);
            clsAnimation.Transparent(PbIcon, PbBlueDes);
            clsAnimation.Transparent(TpProgramNae, PbBlueDes);


        }

        //////////////////Change Deff Texts ////////////////////////////////
        private void TbUserName_TextChanged(object sender, EventArgs e)
        {
            if(TbUsername.Text == "")
            {
                TpFirstname.Visible = true;
            }
            else
                TpFirstname.Visible = false;

        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (TbEmail.Text == "")
            {
                TpEmail.Visible = true;
            }
            else
                TpEmail.Visible = false;
        }
        private void TbPassword_TextChanged(object sender, EventArgs e)
        {
            if (TbPassword.Text == "")
            {
                LpPass.Visible = true;
            }
            else
                LpPass.Visible = false;
        }
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            btnCreatAcc.ForeColor = ChkAgree.Checked ? Color.FromArgb(44, 62, 80) : Color.FromArgb(64, 64, 64);
        }
        ///////////////////////////////////////////////////////////////////////////////////////
       
        
        
        
        
        bool CheckInputsIsDone()
        {
            if (!string.IsNullOrEmpty(TbUsername.Text) && !string.IsNullOrEmpty(TbPassword.Text) && !string.IsNullOrEmpty(TbEmail.Text))
                return true;
            return false;
        }
        private void btnCreatAcc_Click(object sender, EventArgs e)
        {
            if(ChkAgree.Checked)
            {
                if(CheckInputsIsDone())
                {
                frmMainProgramForm frm = new frmMainProgramForm();
                frm.SetUser(TbUsername.Text, TbPassword.Text,TbEmail.Text,img);

                frm.Show();
                this.Hide();
                    frm.FormClosed += (s, args) => Application.Exit();
                }
                else
                {
                    MessageBox.Show(
                    "Please fill in all required fields (Username, Email, and Password) before creating your account.",
                    "Incomplete Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                                            );
                }

            }
            else
            {
                MessageBox.Show(
                "Before creating an account, you must review and agree to the Terms and Conditions.\nPlease read them carefully and confirm your agreement to continue.",
                "Terms and Conditions",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
                );
            }
        }






        /////////////////Aniamtions//////////////////////////////////////////////////////////////
        private void OnHoverBtnAniamtion(object sender, EventArgs e)
        {
            Animations.clsAnimation.AnimationOnHover(sender, e,5);
        }

        private void btnCreatAcc_MouseLeave(object sender, EventArgs e)
        {
            Animations.clsAnimation.AnimationOnUnHover(sender, e,5);

        }

        private void OnImageClick(object sender, EventArgs e)
        {
            img = ((RadioButton)sender).BackgroundImage;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (TbPassword.PasswordChar == '*')
            {
                TbPassword.PasswordChar = '\0';
                btnShowOrHid.BackgroundImage = Properties.Resources.Hiddin;
            }
            else
            {
                TbPassword.PasswordChar = '*';
                btnShowOrHid.BackgroundImage = Properties.Resources.See;

            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////
    }
}
