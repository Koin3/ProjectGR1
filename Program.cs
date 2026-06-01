using System;
using System.Windows.Forms;

namespace ProjectGR1
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // 1. Сначала создаем и показываем форму авторизации
            Login67 loginForm = new Login67();

            // Если пользователь успешно ввел данные и форма закрылась с DialogResult.OK
            if (loginForm.ShowDialog() == DialogResult.OK)
            {
                // 2. Запускаем основное приложение
                Application.Run(new Form1());
            }
            else
            {
                // Иначе закрываем приложение (если нажали крестик на форме логина)
                Application.Exit();
            }
        }
    }
}