using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpLabs
{
    public class CloudStorageAdapter : IFileSystem
    {
        private Dictionary<string, byte[]?> _storage = new Dictionary<string, byte[]?>();

        public CloudStorageAdapter()
        {
            _storage["/"] = null;
        }

        public List<string> ListItems(string path)
        {
            if (!IsDirectory(path))
                return new List<string>();

            string prefix = path == "/" ? "/" : path + "/";
            var items = new HashSet<string>();
            foreach (var key in _storage.Keys)
            {
                if (key.StartsWith(prefix) && key != path)
                {
                    string relative = key.Substring(prefix.Length);
                    int slashIndex = relative.IndexOf('/');
                    string name = slashIndex >= 0 ? relative.Substring(0, slashIndex) : relative;
                    items.Add(name);
                }
            }
            return items.ToList();
        }

        public byte[] ReadFile(string path)
        {
            if (_storage.TryGetValue(path, out var data) && data != null)
                return data;
            throw new FileNotFoundException("Файл не найден в облаке");
        }

        public void WriteFile(string path, byte[] data)
        {
            _storage[path] = data;
            string parent = GetParentPath(path);
            if (!_storage.ContainsKey(parent))
                _storage[parent] = null;
        }

        public void DeleteItem(string path)
        {
            if (IsDirectory(path))
            {
                var toRemove = _storage.Keys
                    .Where(k => k == path || k.StartsWith(path + "/"))
                    .ToList();
                foreach (var key in toRemove)
                    _storage.Remove(key);
            }
            else
            {
                _storage.Remove(path);
            }
        }

        public bool IsDirectory(string path)
        {
            return _storage.ContainsKey(path) && _storage[path] == null;
        }

        private string GetParentPath(string path)
        {
            if (path == "/") return "/";
            int lastSlash = path.LastIndexOf('/');
            return lastSlash == 0 ? "/" : path.Substring(0, lastSlash);
        }
    }
}
