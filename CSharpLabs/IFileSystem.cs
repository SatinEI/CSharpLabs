using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpLabs
{
    public interface IFileSystem
    {
        List<string> ListItems(string path);

        byte[] ReadFile(string path);
        void WriteFile(string path, byte[] data);

        void DeleteItem(string path);

        bool IsDirectory(string path);
    }
}
