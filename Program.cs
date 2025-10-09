namespace Delegate_and_Events
{
    public static class Extensions
    {
        public static T GetMax<T>(this IEnumerable<T> collection, Func<T, float> convertToNumber) where T : class
        {
            if (collection == null)
                throw new ArgumentNullException(nameof(collection));
            if (convertToNumber == null)
                throw new ArgumentNullException(nameof(convertToNumber));

            T maxElement = null;
            float maxValue = float.MinValue;
            foreach (var item in collection)
            {
                float value = convertToNumber(item);
                if (maxElement == null || value > maxValue)
                {
                    maxValue = value;
                    maxElement = item;
                }
            }
            return maxElement;
        }
    }

    // 3. Класс аргументов события с именем файла, наследуемый от EventArgs
    public class FileArgs : EventArgs
    {
        public string FileName { get; }
        public bool Cancel { get; set; }

        public FileArgs(string fileName)
        {
            FileName = fileName;
            Cancel = false;
        }
    }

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
    internal class Program
    {
        static void Main(string[] args)
        {
            FileSearcher searcher = new FileSearcher();

            // Подписываемся на событие, выводим имя файла и отменяем поиск 
            searcher.FileFound += (sender, e) =>
            {
                Console.WriteLine($"Найден файл: {e.FileName}");
                // отмена прохода после нахождения первого exe файла 
                if (Path.GetExtension(e.FileName) == ".exe")
                {
                    e.Cancel = true;
                    Console.WriteLine("Найден .exe файл отмена дальнейшего поиска");
                }
            };

            
            string path = @".\";

            try
            {
                searcher.Search(path);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка поиска: {ex.Message}");
            }

            //файлы в list
            var files = new List<FileInfo>();
            try
            {
                
                DirectoryInfo dir = new DirectoryInfo(path);
                files.AddRange(dir.GetFiles());

                // поиск самого большого файла
                var maxFile = files.GetMax(f => f.Length);
                if (maxFile != null)
                    Console.WriteLine($"Самый большой файл: {maxFile.Name}, размер: {maxFile.Length} байт");
                else
                    Console.WriteLine("Файлы в каталоге отсутствуют.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при работе с файлами: {ex.Message}");
            }

            Console.ReadLine();
        }
    }
}
