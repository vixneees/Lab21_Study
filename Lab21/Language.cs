using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab21
{
    public static class Language
    {
        public static void SetUkrainian(MenuStrip menu)
        {
            menu.Items[0].Text = "Файл";
            menu.Items[1].Text = "Правка";
            menu.Items[2].Text = "Вставка";
            menu.Items[3].Text = "Мова";
            menu.Items[4].Text = "Код";
        }

        public static void SetEnglish(MenuStrip menu)
        {
            menu.Items[0].Text = "File";
            menu.Items[1].Text = "Edit";
            menu.Items[2].Text = "Insert";
            menu.Items[3].Text = "Language";
            menu.Items[4].Text = "Code";
        }
    }
}
