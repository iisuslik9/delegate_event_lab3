using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Delegate_and_Events
{
    public class FileSearcher
    {
        // 3. 
        public event EventHandler<FileArgs>? FileFound;

        public void Search(string directoryPath)
        {
            if (!Directory.Exists(directoryPath))
                throw new DirectoryNotFoundException(directoryPath);

            foreach (string file in Directory.EnumerateFiles(directoryPath, "*", SearchOption.AllDirectories))
            {
                var args = new FileArgs(file);
                OnFileFound(args);
                if (args.Cancel)
                {
                    Console.WriteLine("Поиск отменён.");
                    break;
                }
            }
        }

        protected virtual void OnFileFound(FileArgs e)
        {
            FileFound?.Invoke(this, e);
        }
    }
}
