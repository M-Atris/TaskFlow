using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Animations;

namespace ToDoList
{
    internal class clsTags : clsAnimation
    {

        Font _TaskFont = new Font("Segoe UI", 30, FontStyle.Regular);

        public FlowLayoutPanel _MyTagsPanel = new FlowLayoutPanel();

        FlowLayoutPanel _MyAllTask = new FlowLayoutPanel();
        frmMainProgramForm _FrmMainProgram;

        byte TagsCount = 0;

        public List<string> _TagsList = new List<string>();

        /////////////////////////////////////////////

        public clsTags(FlowLayoutPanel flowLayoutPanel, frmMainProgramForm frmMainProgram)
        {
            _MyTagsPanel = flowLayoutPanel;

            
            _FrmMainProgram = frmMainProgram;
        }
        /////////////////////////////////////////////


        /////////////////////////////////////////////

        Button AddTagButton(string Text)
        {
            Button TpTaskBtn = new Button();
            TpTaskBtn.Text = Text;
            TpTaskBtn.Font = _TaskFont;

            TpTaskBtn.ForeColor = Color.WhiteSmoke;

            TpTaskBtn.Margin = new Padding(0, 15, 0, 0);
            TpTaskBtn.AutoSize = true;
            //TpTaskBtn.Size = new Size(50, 50);
            TpTaskBtn.TextAlign = ContentAlignment.MiddleCenter;

            TpTaskBtn.FlatStyle = FlatStyle.Flat;
            TpTaskBtn.FlatAppearance.BorderSize = 0;

            TpTaskBtn.FlatAppearance.MouseOverBackColor = Color.Transparent;
            TpTaskBtn.FlatAppearance.MouseDownBackColor = Color.Transparent;

            if(Text == "All Tasks")
            {
                TpTaskBtn.BackgroundImage = Properties.Resources._02_Shap_For_tag_bar1;
            }

            TpTaskBtn.BackgroundImageLayout = ImageLayout.Stretch;



            //////////////////////////////
            TpTaskBtn.MouseHover += (s, e) =>
            {
                clsAnimation.AnimationOnHover(s, e, 10);
                clsAnimation.ChangeForceColor(s, e, Color.Gray);
            };
            TpTaskBtn.MouseLeave += (s, e) =>
            {
                clsAnimation.AnimationOnUnHover(s, e, 10);
                clsAnimation.ChangeForceColor(s, e, Color.WhiteSmoke);

            };

            TpTaskBtn.Click += OnClick_Event;


            return TpTaskBtn;

        }

        PictureBox ImageAfterTag(Image img)
        {
            PictureBox pb = new PictureBox
            {
                Size = new Size(50, 50),
                SizeMode = PictureBoxSizeMode.Zoom,

            };

            pb.Image = img;
            pb.Margin = new Padding(5, 30, 0, 0);


            return pb;
        }

        FlowLayoutPanel CreateMainTagPanel()
        {
            FlowLayoutPanel TaskPanel = new FlowLayoutPanel();

            TaskPanel.Size = new Size(335, 92);
            //TaskPanel.BackColor = Color.FromArgb(250, 255, 255);
            TaskPanel.Margin = new Padding(0, 10, 0, 10);
            return TaskPanel;
        }

        FlowLayoutPanel NewTag(string TagText, Image img)
        {
            FlowLayoutPanel TagPanel = CreateMainTagPanel();

            TagPanel.Controls.Add(AddTagButton(TagText));
            TagPanel.Controls.Add(ImageAfterTag(img));


            return TagPanel;
        }

        ///////////////////////////////////


        private void OnClick_Event(Object sender, EventArgs e)
        {

            Button btn = (Button)sender;


            foreach (Control container in _MyTagsPanel.Controls)
            {
                foreach (Control c in container.Controls)
                {
                    if (c is Button b)
                        b.BackgroundImage = null;
                }
            }

            btn.BackgroundImage = Properties.Resources._02_Shap_For_tag_bar1;
            

            if (_MyAllTask.Controls.Count > 0)
            {
                for(int c = _TagsList.Count - 1 ;c >= 0;c--)
                {
                    if(btn.Text == _TagsList[c])
                    {
                        _FrmMainProgram.EmptySearchBar();
                        _FrmMainProgram.TpTagName.Text = _TagsList[c];
                        FillTasksByTag(_TagsList[c]);
                        return;
                    }
                    
                }

            }
           
        }

        void FillTasksByTag(string TagText)
        {

            foreach (FlowLayoutPanel Fp in _MyAllTask.Controls)
            {

                bool hasTag = false;
                foreach (Control ctrl in Fp.Controls)
                {
                    if (ctrl is Label tg && tg.Text == TagText && tg.Tag == "Tag" || TagText == "All Tasks")
                    {
                        hasTag = true;
                        break;
                    }
                }

                Fp.Visible = hasTag;
            }
        }



        /////////////Public/////////////////////////

        public FlowLayoutPanel AddNewTag(string TagText, Image img)
        {
            TagsCount++;
            FlowLayoutPanel New_Tag = NewTag(TagText,img);
            _TagsList.Add(TagText);


            _MyTagsPanel.Controls.Add(New_Tag);



            return _MyTagsPanel;

        }

        public void LoadTasks(FlowLayoutPanel TasksPanel)
        {
            _MyAllTask = TasksPanel;
        }

        public List<string> LoadTagsList()
        {
            return _TagsList;
        }

        public void CheckTagActiveImage()
        {
            foreach(FlowLayoutPanel Fp in _MyAllTask.Controls)
            {
                foreach(Control ctrl in Fp.Controls)
                {
                    if(ctrl is Button btn)
                    {
                        if(btn.Tag == "Acitve")
                        {

                        }
                    }
                }
            }
        }


        /////////////////////////////////////////////

    }
}
