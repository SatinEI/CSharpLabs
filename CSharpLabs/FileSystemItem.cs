using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpLabs
{
    public abstract class FileSystemItem
    {
        public string Name { get; set; }

        protected FileSystemItem(string name)
        {
            Name = name;
        }

        public abstract long GetSize();

        public virtual void Add(FileSystemItem item)
        {
            throw new NotSupportedException("Добавление поддерживается только папками.");
        }

        public virtual void Remove(FileSystemItem item)
        {
            throw new NotSupportedException("Удаление поддерживается только папками.");
        }

        public virtual FileSystemItem? GetChild(int index)
        {
            throw new NotSupportedException("Доступ по индексу поддерживается только папками.");
        }
    }
}
