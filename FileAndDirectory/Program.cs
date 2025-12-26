using System.IO;

namespace FileAndDirectory
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1
            File.Create("test.txt").Close();
            File.WriteAllText("test.txt", "Salam,Dunya!");
            string result = File.ReadAllText("test.txt");
            Console.WriteLine(result);
            // 2
            if (File.Exists("test.txt"))
            {
                Console.WriteLine("Fayl movcuddur");
            }
            else
            {
                Console.WriteLine("Fayl movcud deyil");
            }
            // 3
            File.Create("notes.txt").Close();
            Console.WriteLine("Enter a few sentences");
            while (true)
            {
                string Sentences = Console.ReadLine();
                if (string.IsNullOrEmpty(Sentences))
                {
                    break;
                }
                else
                {
                    File.AppendAllText("notes.txt", Sentences + "\n");
                }

            }
            foreach (var line in File.ReadLines("notes.txt"))
            {
                Console.WriteLine(line);
            }
            // 4
            Directory.CreateDirectory("MyFiles");
            File.WriteAllText("MyFiles\\file1.txt", "Birinci fayl");
            File.WriteAllText("MyFiles\\file2.txt", "Ikinci fayl");
            File.WriteAllText("MyFiles\\file3.txt", "Ucuncu fayl");
            string[] files = Directory.GetFiles("MyFiles");
            foreach (var item in files)
            {
                Console.WriteLine(item);

            }
            // 5
            File.Create("data.txt").Close();

            if (File.Exists("data.txt"))
            {
                Directory.CreateDirectory("Backup");
                if (File.Exists("Backup\\data_" + DateTime.Now.ToString("yyyyMMdd") + ".txt"))
                {
                    File.Delete("Backup\\data_" + DateTime.Now.ToString("yyyyMMdd") + ".txt");
                }
                File.Move("data.txt", "Backup\\data_" + DateTime.Now.ToString("yyyyMMdd") + ".txt");
            }
            // 6
            string[] file = Directory.GetFiles("Backup");
            foreach (var f in file)
            {
                Console.WriteLine(f);
            }

            string[] massiv = Directory.GetFiles("logs");
            foreach (var f in massiv)
            {
                if (File.ReadAllText(f).Contains("error"))
                {
                    Console.WriteLine(f);
                }

            }// 7
            string dPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);

            string[] all = Directory.GetFiles(dPath);

            foreach (var f in all)
            {
                if (Path.GetExtension(f) == ".txt")
                {
                    FileInfo info = new FileInfo(f);
                    Console.WriteLine($"{info.Name} - {info.Length} bayt");
                }
            }
            // 8
            string[] all1 = Directory.GetFiles("Articles");
            string mergedFile = Path.Combine("Articles", "all_articles.txt");
            if (File.Exists(mergedFile))
                File.Delete(mergedFile);
            foreach (var f in all1)
            {
                if (Path.GetExtension(f) == ".txt" && Path.GetFileName(f) != "all_articles.txt")
                {
                    string content = File.ReadAllText(f);
                    File.AppendAllText(mergedFile, content+"\n");
                }
            }
        }
    }
}
