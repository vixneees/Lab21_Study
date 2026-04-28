using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab21
{
    public static class Manager
    {
        public static void OpenFile(Form1 parent)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "RTF files (*.rtf)|*.rtf";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                Form2 child = new Form2();
                child.MdiParent = parent;
                child.Show();

                child.MyRichTextBox.LoadFile(ofd.FileName);
            }
        }

        public static void SaveFile(Form2 form)
        {
            if (form == null) return;

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "RTF files (*.rtf)|*.rtf";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                form.MyRichTextBox.SaveFile(sfd.FileName);
            }
        }
    }
}
