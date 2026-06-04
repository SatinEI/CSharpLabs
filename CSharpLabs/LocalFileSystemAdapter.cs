using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpLabs
{
    public class LocalFileSystemAdapter : IFileSystem
    {
        private readonly Folder _root;

        public LocalFileSystemAdapter(Folder root)
        {
            _root = root;
        }

        private FileSystemItem? FindItem(string path)
        {
            if (path == "/")
                return _root;

            string[] parts = path.TrimStart('/').Split('/', StringSplitOptions.RemoveEmptyEntries);
            FileSystemItem current = _root;
            foreach (var part in parts)
            {
                if (current is Folder folder)
                {
                    current = folder.GetChildByName(part);
                    if (current == null) return null;
                }
                else return null;
            }
            return current;
        }

        public List<string> ListItems(string path)
        {
            var item = FindItem(path);
            if (item is Folder folder)
            {
                return folder.GetChildNames();
            }
            return new List<string>();
        }

        public byte[] ReadFile(string path)
        {
            var item = FindItem(path);
            if (item is File file)
                return file.Data;
            throw new FileNotFoundException("Файл не найден");
        }

        public void WriteFile(string path, byte[] data)
        {
            DeleteItem(path);

            string parentPath = GetParentPath(path);
            string fileName = Path.GetFileName(path);

            var parent = FindItem(parentPath) as Folder;
            if (parent == null)
                throw new DirectoryNotFoundException("Родительская папка не найдена");

            var newFile = new File(fileName, data.Length, data);
            parent.Add(newFile);
        }

        public void DeleteItem(string path)
        {
            var item = FindItem(path);
            if (item == null) return;

            string parentPath = GetParentPath(path);
            var parent = FindItem(parentPath) as Folder;
            parent?.Remove(item);
        }

        public bool IsDirectory(string path)
        {
            var item = FindItem(path);
            return item is Folder;
        }

        private string GetParentPath(string path)
        {
            if (path == "/") return "/";
            int lastSlash = path.LastIndexOf('/');
            if (lastSlash <= 0) return "/";
            return path.Substring(0, lastSlash);
        }
    }

    public static class FolderExtensions
    {
        public static List<string> GetChildNames(this Folder folder)
        {
            return folder.Children.Select(c => c.Name).ToList();
        }
    }

}
