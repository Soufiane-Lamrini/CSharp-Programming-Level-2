using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Journal_d_activité
{
    public class ActivityLog : IDisposable
    {
        public void Dispose() {
            if (_disposed) return;

            _writer.Dispose();
            Console.WriteLine("ActivityLog libéré");
            _disposed = true;
        }

        private StreamWriter _writer;
        private bool _disposed;
        public ActivityLog(string path) {
            _writer = new StreamWriter(path, true);
        }

        public void Write(string message)
        {
            if (_disposed)
                throw new ObjectDisposedException(nameof(ActivityLog));

            _writer.WriteLine("[" + DateTime.Now.ToString("HH:mm:ss") + "] " + message);
        }

       
    }
}
