using System.Text;

namespace CSharpLabs
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var root = new Folder("/");
            var docs = new Folder("Documents");
            var photos = new Folder("Photos");
            var file1 = new File("readme.txt", 100, Encoding.UTF8.GetBytes("Содержимое readme"));
            var file2 = new File("image.jpg", 2048);
            var file3 = new File("notes.txt", 50, Encoding.UTF8.GetBytes("Заметки"));
            docs.Add(file1);
            photos.Add(file2);
            root.Add(docs);
            root.Add(photos);
            root.Add(file3);
            Console.WriteLine($"Размер корневой папки: {root.GetSize()} байт\n");
            IFileSystem localFS = new LocalFileSystemAdapter(root);
            IFileSystem cloudFS = new CloudStorageAdapter();
            ((CloudStorageAdapter)cloudFS).WriteFile("/CloudRoot/", null);
            SyncFacade sync = new SyncFacade(localFS, cloudFS);
            sync.SyncFolder("/", "/CloudRoot/");
            Console.WriteLine("\nСодержимое облака после синхронизации:");
            ListCloudContents(cloudFS, "/CloudRoot/", 0);
            var backupRoot = new Folder("Backup");
            IFileSystem backupLocalFS = new LocalFileSystemAdapter(backupRoot);
            SyncFacade backup = new SyncFacade(cloudFS, backupLocalFS);
            backup.Backup("/CloudRoot/", "/");

            Console.WriteLine("\nСодержимое локального Backup:");
            PrintFileSystem(backupRoot, 0);

            Console.ReadKey();
        }

        static void ListCloudContents(IFileSystem fs, string path, int indent)
        {
            var items = fs.ListItems(path);
            foreach (var item in items)
            {
                string fullPath = path.EndsWith("/") ? path + item : path + "/" + item;
                Console.WriteLine(new string(' ', indent * 2) + (fs.IsDirectory(fullPath) ? "[DIR] " : "[FILE] ") + item);
                if (fs.IsDirectory(fullPath))
                    ListCloudContents(fs, fullPath, indent + 1);
            }
        }

        static void PrintFileSystem(Folder folder, int indent)
        {
            Console.WriteLine(new string(' ', indent * 2) + "[DIR] " + folder.Name);
            foreach (var child in folder.Children)
            {
                if (child is File file)
                    Console.WriteLine(new string(' ', (indent + 1) * 2) + "[FILE] " + file.Name + $" ({file.Size} bytes)");
                else if (child is Folder subFolder)
                    PrintFileSystem(subFolder, indent + 1);
            }
        }
    }
}
