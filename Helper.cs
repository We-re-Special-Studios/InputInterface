using SDG.Unturned;
using System;

namespace InputInterface
{
    static class Helper
    {
        public static void Print(string message)
        {
            UnturnedLog.info($"InputInterface - [INFO] - {message}");

            Console.WriteLine(message);
        }

        public static void Warning(string message)
        {
            UnturnedLog.warn($"InputInterface - [WARN] - {message}");
            
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(message);
            Console.ResetColor();
        }

        public static void Error(string message)
        {
            UnturnedLog.error($"InputInterface - [ERRO] {message}");

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(message);
            Console.ResetColor();
        }
    }
}
