using System;
using System.Windows.Forms;

namespace Example7_Lesson2_Class
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Lesson2_Example4());
        }
    }
}
