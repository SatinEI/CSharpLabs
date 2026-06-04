using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpLabs
{
    public class Folder : FileSystemItem
    {
        private List<FileSystemItem> _items = new List<FileSystemItem>();
        public IReadOnlyList<FileSystemItem> Children => _items.AsReadOnly();

        public Folder(string name) : base(name) { }

        public override long GetSize()
        {
            return _items.Sum(item => item.GetSize());
        }

        public override void Add(FileSystemItem item)
        {
            _items.Add(item);
        }

        public override void Remove(FileSystemItem item)
        {
            _items.Remove(item);
        }

        public override FileSystemItem? GetChild(int index)
        {
            if (index >= 0 && index < _items.Count)
                return _items[index];
            return null;
        }

        public FileSystemItem? GetChildByName(string name)
        {
            return _items.FirstOrDefault(i => i.Name == name);
        }
    }
}
