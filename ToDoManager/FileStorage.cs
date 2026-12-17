using System.IO;
using System.Text.Json;

namespace ToDoManager
{
        internal class FileStorage
        {
            private readonly string path;

            public FileStorage(string path)
            {
                this.path = path;
            }

            public ToDoStorage Load()
            {
                if (!File.Exists(path))
                {
                    return new ToDoStorage();
                }

                string json = File.ReadAllText(path);

                ToDoStorage storage =
                    JsonSerializer.Deserialize<ToDoStorage>(json);

                if (storage == null)
                {
                    throw new InvalidDataException(
                        "Файлът не съдържа данни за задачите.");
                }

                return storage;
            }

            public void Save(ToDoStorage storage)
            {

                string json =
                    JsonSerializer.Serialize(storage);

                File.WriteAllText(path, json);
            }
        }
}
