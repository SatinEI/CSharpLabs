using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpLabs
{
    public class SyncFacade
    {
        private readonly IFileSystem _source;
        private readonly IFileSystem _target;

        public SyncFacade(IFileSystem source, IFileSystem target)
        {
            _source = source;
            _target = target;
        }

        public void SyncFolder(string sourcePath, string targetPath)
        {
            if (!_source.IsDirectory(sourcePath))
                throw new ArgumentException("Исходный путь не является папкой");

            if (!_target.IsDirectory(targetPath))
            {
            }

            var items = _source.ListItems(sourcePath);
            foreach (var itemName in items)
            {
                string sourceItemPath = Combine(sourcePath, itemName);
                string targetItemPath = Combine(targetPath, itemName);

                if (_source.IsDirectory(sourceItemPath))
                {
                    if (!_target.IsDirectory(targetItemPath))
                        _target.WriteFile(targetItemPath, new byte[0]);
                    SyncFolder(sourceItemPath, targetItemPath);
                }
                else
                {
                    byte[] data = _source.ReadFile(sourceItemPath);
                    _target.WriteFile(targetItemPath, data);
                    Console.WriteLine($"Синхронизирован файл: {sourceItemPath} - {targetItemPath}");
                }
            }
        }

        public void Backup(string sourcePath, string backupPath)
        {
            Console.WriteLine($"резервноe копирования из {sourcePath} в {backupPath}");
            SyncFolder(sourcePath, backupPath);
        }

        private string Combine(string path1, string path2)
        {
            if (path1.EndsWith("/"))
                return path1 + path2;
            return path1 + "/" + path2;
        }
    }
}
