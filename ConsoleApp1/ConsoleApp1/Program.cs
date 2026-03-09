using System;
using System.Runtime.InteropServices;

class Program
{
    [DllImport("user32.dll")]
    static extern int MessageBox(IntPtr hWnd, string text, string caption, uint type);

    const uint MB_YESNO = 0x00000004;

    static void Main()
    {
        bool playAgain = true;

        while (playAgain)
        {
            int min = 0;
            int max = 100;
            bool guessed = false;

            while (!guessed)
            {
                int guess = (min + max) / 2;

                int result = MessageBox(IntPtr.Zero,
                    $"Ваше число {guess}?\nYes = Вгадав\nNo = Менше",
                    "Вгадування",
                    MB_YESNO);

                if (result == 6)
                {
                    MessageBox(IntPtr.Zero, "Я вгадав!", "Win!", 0);
                    guessed = true;
                }
                else
                {
                    max = guess - 1;
                }
            }

            int again = MessageBox(IntPtr.Zero,
                "Зіграти ще раз?",
                "Game",
                MB_YESNO);

            playAgain = again == 6;
        }
    }
}

using System;
using System.Runtime.InteropServices;
using System.Threading;

class Program
{
    [DllImport("user32.dll")]
    static extern IntPtr FindWindow(string className, string windowName);

    [DllImport("user32.dll")]
    static extern bool SetWindowText(IntPtr hWnd, string text);

    static void Main()
    {
        IntPtr notepad = FindWindow("Notepad", null);

        if (notepad == IntPtr.Zero)
        {
            Console.WriteLine("Notepad не знайдено");
            return;
        }

        while (true)
        {
            string time = DateTime.Now.ToString("HH:mm:ss");
            SetWindowText(notepad, "Notepad | Time: " + time);

            Thread.Sleep(1000);
        }
    }
}