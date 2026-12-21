using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Traffic_Light_Project
{
    public class clsLogger
    {
        public delegate void LogAction(string message);

        private LogAction _logAction;

        public clsLogger(LogAction logAction)
        {
            _logAction = logAction;
        }

        public void ChangeMethod(LogAction action)
        {
            _logAction = action;
        }

        public void Log(string message)
        {
            _logAction?.Invoke(message);
        }

        public void AddMethod(LogAction action)
        { 
            _logAction += action; 
        }
        public void RemoveMethod(LogAction action)
        {
            _logAction -= action;
        }


    }
}
