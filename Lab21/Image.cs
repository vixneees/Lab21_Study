using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab21
{
    public static class ImageManager 
    {
        public static void InsertImage(RichTextBox rtb)
        {
            if (rtb == null) return;
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Images|*.jpg;*.png;*.bmp";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                System.Drawing.Image img = System.Drawing.Image.FromFile(ofd.FileName);
                Clipboard.SetImage(img);
                rtb.Paste();
            }
        }
    }
}
