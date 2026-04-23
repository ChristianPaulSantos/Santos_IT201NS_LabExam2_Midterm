using System;
using System.Windows.Forms;

namespace Example9_Lesson4
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Lesson4_Example3());
        }
    }
}
