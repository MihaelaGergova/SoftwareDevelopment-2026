using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToDoManager
{
    internal class ToDoService
    {
        private readonly ToDoStorage storage;
        private readonly FileStorage fileStorage;

        public ToDoService(FileStorage file)
        {
            fileStorage = file;
            storage = fileStorage.Load();
        }

        public IReadOnlyList<TodoItem> GetAll()
        {
            return storage.Todos.AsReadOnly();
        }


        public void Add(string title, string description, DateTime dueDate)
        {
            TodoItem todo = new TodoItem(storage.NextId, title, description, dueDate);

            storage.Todos.Add(todo);
            storage.NextId++;

            fileStorage.Save(storage);
        }

        public TodoItem FindById(int id)
        {
            foreach (TodoItem todo in storage.Todos)
            {
                if (todo.Id == id)
                {
                    return todo;
                }
            }

            return null;
        }

        public void Complete(int id)
        {
            TodoItem todo = FindById(id);

            if (todo == null)
                throw new ArgumentException("Няма задача с такова ID");

            todo.Completed();

            fileStorage.Save(storage);
        }

        public void Delete(int id)
        {
            TodoItem todo = FindById(id);

            if (todo == null)
                throw new ArgumentException("Няма задача с такова ID");

            storage.Todos.Remove(todo);
            fileStorage.Save(storage);

        }
    }
}
