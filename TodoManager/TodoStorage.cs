using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class TodoStorage
    {
        public int NextId { get; set; } = 1;
        public List<TodoItem> Todos { get; set; } = new();
    }
}
