using System;

namespace Delegate_and_Events
{
    
    internal class Program
    {
        static void Main(string[] args)
        {
            FileSearcher searcher = new FileSearcher();
           
            searcher.FileFound += (sender, e) =>                     //обработчик события
            {
                Console.WriteLine($"Найден файл: {e.FileName}");
                // отмена прохода после первого exe файла 
                if (Path.GetExtension(e.FileName) == ".exe")
                {
                    e.Cancel = true;
                    Console.WriteLine("Найден .exe, отмена дальнейшего поиска");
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
                    Console.WriteLine("пустой каталог");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }

            Console.ReadLine();
        }
    }
}
