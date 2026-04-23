using System;
using System.Windows.Forms;

namespace Example8_Lesson3_Class
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Lesson3_Example2());
        }
    }
}
