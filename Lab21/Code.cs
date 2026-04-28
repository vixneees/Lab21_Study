using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Lab21
{
    public static class Code
    {
        public static void Highlight(RichTextBox rtb)
        {
            if (rtb == null) return;

            int originalIndex = rtb.SelectionStart;
            int originalLength = rtb.SelectionLength;
            rtb.SelectAll();
            rtb.SelectionColor = Color.Black;

            string[] keywords = { "int", "double", "if", "else", "for", "while" };

            foreach (string word in keywords)
            {
                int start = 0;
                while ((start = rtb.Text.IndexOf(word, start)) != -1)
                {
                    rtb.Select(start, word.Length);
                    rtb.SelectionColor = Color.Pink; 
                    
                    start += word.Length;
                }
            }

            rtb.SelectionStart = originalIndex;
            rtb.SelectionLength = originalLength;
            rtb.SelectionColor = Color.Black;
        }
    }
}
