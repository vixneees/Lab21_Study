using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab21
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private Form2 GetActiveForm()
        {
            return this.ActiveMdiChild as Form2;
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Form2 child = new Form2();
            child.MdiParent = this;
            child.Show();
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            Manager.OpenFile(this);
        }

        private void toolStripMenuItem3_Click(object sender, EventArgs e)
        {
            Manager.SaveFile(GetActiveForm());
        }

        private void toolStripMenuItem4_Click(object sender, EventArgs e)
        {
            Formatter.ChangeFont(GetActiveForm()?.MyRichTextBox);
        }

        private void toolStripMenuItem5_Click(object sender, EventArgs e)
        {
            Formatter.AlignLeft(GetActiveForm()?.MyRichTextBox);
        }

        private void toolStripMenuItem6_Click(object sender, EventArgs e)
        {
            Formatter.AlignCenter(GetActiveForm()?.MyRichTextBox);
        }

        private void toolStripMenuItem7_Click(object sender, EventArgs e)
        {
            Formatter.AlignRight(GetActiveForm()?.MyRichTextBox);
        }

        private void toolStripMenuItem8_Click(object sender, EventArgs e)
        {
            ImageManager.InsertImage(GetActiveForm()?.MyRichTextBox);
        }

        private void toolStripMenuItem9_Click(object sender, EventArgs e)
        {
            Language.SetUkrainian(menuStrip1);
        }

        private void toolStripMenuItem10_Click(object sender, EventArgs e)
        {
            Language.SetEnglish(menuStrip1);
        }

        private void toolStripMenuItem11_Click(object sender, EventArgs e)
        {
            Code.Highlight(GetActiveForm()?.MyRichTextBox);
        }
    }
}
