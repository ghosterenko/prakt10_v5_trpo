using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace prakt10
{
    public sealed class Logger
    {
        private static Logger ins;

        private Logger() { }

        public static Logger Ins
        {
            get
            {
                if (ins == null)
                    ins = new Logger();
                return ins;
            }
        }

        public void Log(string message)
        {
            File.AppendAllText("backup_log.txt", $"{message}\n");
        }
    }
}
