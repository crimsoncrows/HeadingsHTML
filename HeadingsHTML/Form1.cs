using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HeadingsHTML
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void guna2TextBox1_TextChanged(object sender, EventArgs e)
        {
                
        }

       

        private void Form1_Load(object sender, EventArgs e)
        {
            result.Multiline = true;
            result.WordWrap = true;
            result.AcceptsReturn = true;
            previews.Multiline = true;
            previews.WordWrap = true;
            previews.AcceptsReturn = true;
            txt_box.Multiline = true;
            txt_box.WordWrap = true;
            txt_box.AcceptsReturn = true;
            result.ReadOnly = true;
            previews.ReadOnly = true;

            result.ScrollBars = ScrollBars.Vertical;
            txt_box.ScrollBars = ScrollBars.Vertical;
            previews.ScrollBars = ScrollBars.Vertical;

        }

        private void start_tag_SelectedIndexChanged(object sender, EventArgs e)
        {
            previews.Text = txt_box.Text;
            
            if (tag_html.SelectedIndex == 0)
                previews.Font = new Font("SF Pro Display", 32);
         
                
            else if (tag_html.SelectedIndex == 1)
                previews.Font = new Font("SF Pro Display", 24);
            else if (tag_html.SelectedIndex == 2)
                previews.Font = new Font("SF Pro Display", 18.72f);
            else if (tag_html.SelectedIndex == 3)
                previews.Font = new Font("SF Pro Display", 16);
            else if (tag_html.SelectedIndex == 4)
                previews.Font = new Font("SF Pro Display", 13.28f);
            else if (tag_html.SelectedIndex == 5)
                previews.Font = new Font("SF Pro Display", 10.72f);
            else if (tag_html.SelectedIndex == 6)
                previews.Font = new Font("SF Pro Display", 16);
        }

        private void btn_Click(object sender, EventArgs e)
        {
           

            if(tag_html.SelectedIndex == 6)
            {
                ParagraphGen();
            }
            else
            {
                HeadingCreator();
            }
        }



       public void HeadingCreator()
        {
            try
            {
                String start_tag = tag_html.Text;
                char[] end_tag = { '<', '/', 'h', '0', '>' };
                char head_num = start_tag[2];
                end_tag[3] = head_num;
                string ending_tag = new string(end_tag);

                String headings = start_tag + txt_box.Text + ending_tag;
                result.Text = result.Text + Environment.NewLine + headings;
            }
        catch
            
            { 


                MessageBox.Show("An error occurred, or your input is invalid.","Error", MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
        }

        private void clearbtn_Click(object sender, EventArgs e)
        {
            txt_box.Text = "";
            MessageBox.Show("Input cleared", "Cleared", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private void guna2GradientButton1_Click(object sender, EventArgs e)
        {
            result.Text = "";
            MessageBox.Show("Output cleared", "Cleared", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private void copybtn_Click(object sender, EventArgs e)
        {
            try
            {
                Clipboard.SetText(result.Text);
                MessageBox.Show("Copied to Clipboard", "Copied", MessageBoxButtons.OK, MessageBoxIcon.Information);


            }
            catch
            {
                MessageBox.Show("An error occurred, or output is empty.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to quit? Work will be lost.", "Confirm Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question);


            if (result == DialogResult.Yes)
            {

            }
            else if (result == DialogResult.No)
            {
                e.Cancel= true;
            }
              
        }

        private void txt_box_TextChanged(object sender, EventArgs e)
        {
            previews.Text = txt_box.Text;

            if (tag_html.SelectedIndex == 0)
                previews.Font = new Font("SF Pro Display", 32);
            else if (tag_html.SelectedIndex == 1)
                previews.Font = new Font("SF Pro Display", 24);
            else if (tag_html.SelectedIndex == 2)
                previews.Font = new Font("SF Pro Display", 18.72f);
            else if (tag_html.SelectedIndex == 3)
                previews.Font = new Font("SF Pro Display", 16);
            else if (tag_html.SelectedIndex == 4)
                previews.Font = new Font("SF Pro Display", 13.28f);
            else if (tag_html.SelectedIndex == 5)
                previews.Font = new Font("SF Pro Display", 10.72f);
            else if (tag_html.SelectedIndex == 6)
                previews.Font = new Font("SF Pro Display", 16);
        }


       public void ParagraphGen()
        {
            String start_tag = tag_html.Text;
            char[] end_tag = { '<', '/', 'p', '>' };
            string ending_tag = new string(end_tag);
            String headings = start_tag + txt_box.Text + ending_tag;
            result.Text = result.Text + Environment.NewLine + headings;
        }

        private void previews_TextChanged(object sender, EventArgs e)
        {

        }
    }
    }

