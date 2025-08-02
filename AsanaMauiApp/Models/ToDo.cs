using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AsanaMauiApp.Models
{
    public class ToDo
    {
        public string? name { get; set; }
        public string? description { get; set; }
        public bool? isCompleted { get; set; }
        public int? priority { get; set; }

        public int Id { get; set; }

        public DateTime DueDate { get; set; } = DateTime.Today;

        public int? ProjectId { get; set; }  // null means not tied to a project
        public int UserId { get; set; }  // <- Added for user ownership

        public override string ToString()
        {
            return $"[{Id}] {name} - {description}";
        }

        public string PriorityText
        {
            get
            {
                return priority switch
                {
                    0 => "Low Priority",
                    1 => "Medium Priority",
                    2 => "High Priority",
                    _ => "Unknown Priority"
                };
            }
        }

    }
}
