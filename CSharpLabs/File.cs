using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace CSharpLabs
{
    public class File : FileSystemItem
    {
        public long Size { get; private set; }
        public byte[] Data { get; set; }

        public File(string name, long size, byte[]? data = null) : base(name)
        {
            Size = size;
            Data = data ?? new byte[size];
        }

        public override long GetSize() => Size;
    }
}
