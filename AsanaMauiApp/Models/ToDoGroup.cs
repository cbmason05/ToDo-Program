using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AsanaMauiApp.Models
{
    public class ToDoGroup : ObservableCollection<ToDo>
    {
        public string ProjectName { get; private set; }

        public ToDoGroup(string projectName, IEnumerable<ToDo> todos) : base(todos)
        {
            ProjectName = projectName;
        }
    }
}
