using AsanaMauiApp.Models;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Threading.Tasks;

namespace AsanaMauiApp.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<ToDo> ToDoList { get; set; } = new();
        public ObservableCollection<ToDo> FilteredToDoList { get; set; } = new();
        public ToDo NewItem { get; set; } = new();
        public string SearchQuery { get; set; } = string.Empty;

        private int _nextId = 1;

        private int _selectedSortIndex = 0;
        public int SelectedSortIndex
        {
            get => _selectedSortIndex;
            set
            {
                if (_selectedSortIndex != value)
                {
                    _selectedSortIndex = value;
                    OnPropertyChanged();  // Notify UI
                    FilterToDos();       // Re-run filtering & sorting
                }
            }
        }

        public List<Project> Projects { get; set; }
        public Project? SelectedProject { get; set; }

        public ObservableCollection<ToDoGroup> GroupedToDos { get; set; } = new();
        public ObservableCollection<User> AvailableUsers { get; set; } = new();

        public ObservableCollection<User> Users { get; set; } = new();
        private User? _currentUser;
        private User _selectedUser;
        public User SelectedUser
        {
            get => _selectedUser;
            set
            {
                if (_selectedUser != value)
                {
                    _selectedUser = value;
                    CurrentUser = value;
                    FilterToDos();
                    OnPropertyChanged();
                }
            }
        }

        public User? CurrentUser
        {
            get => _currentUser;
            set
            {
                if (_currentUser != value)
                {
                    _currentUser = value;
                    OnPropertyChanged(nameof(CurrentUser));
                    FilterToDos();  // Refresh todo list on user change
                }
            }
        }

        public MainViewModel()
        {
            Projects = new List<Project>
                {
                    new Project { Id = 1, Name = "Work" },
                    new Project { Id = 2, Name = "School" },
                    new Project { Id = 3, Name = "Personal" }
                };
            Users.Add(new User { Id = 1, Username = "Alice" });
            Users.Add(new User { Id = 2, Username = "Bob" });
            Users.Add(new User { Id = 3, Username = "Charlie" });

            Users.Add(new User { Id = 1, Username = "admin", Password = "1234" });
            Users.Add(new User { Id = 2, Username = "guest", Password = "guest" });
            // Optionally set default user
            CurrentUser = Users.First(); // e.g., auto-login as admin
            Users.Add(new User { Id = 1, Username = "admin", Password = "admin" });
            Users.Add(new User { Id = 2, Username = "user", Password = "user" });
            AvailableUsers.Add(Users[0]);
            AvailableUsers.Add(Users[1]);

            // Optional: Start with an empty filtered list
            FilterToDos();
        }

        public void AddToDo()
        {
            if (CurrentUser == null) return;
            var newTodo = new ToDo
            {
                name = NewItem.name,
                description = NewItem.description,
                priority = NewItem.priority,
                isCompleted = NewItem.isCompleted,
                DueDate = NewItem.DueDate,
                Id = _nextId++,
                ProjectId = SelectedProject?.Id,
                UserId = CurrentUser.Id

            };

            ToDoList.Add(newTodo);
            NewItem = new ToDo();
            OnPropertyChanged(nameof(NewItem));

            FilterToDos();
            GroupToDos();

        }

        public bool Login(string username, string password)
        {
            var user = Users.FirstOrDefault(u => u.Username == username && u.Password == password);
            if (user != null)
            {
                CurrentUser = user;
                FilterToDos(); // Show only that user's tasks
                return true;
            }
            return false;
        }


        public void FilterToDos()
        {
            var query = SearchQuery?.ToLower() ?? "";

            var filtered = ToDoList
                .Where(t => t.UserId == CurrentUser?.Id)
                .Where(t => string.IsNullOrEmpty(query) ||
                    (t.name?.ToLower().Contains(query) ?? false) ||
                    (t.description?.ToLower().Contains(query) ?? false))
                .ToList();

            switch (SelectedSortIndex)
            {
                case 1: // Name (A-Z)
                    filtered = filtered.OrderBy(t => t.name ?? "").ToList();
                    break;
                case 2: // Name (Z-A)
                    filtered = filtered.OrderByDescending(t => t.name ?? "").ToList();
                    break;
                case 3: // Priority (Low to High)
                    filtered = filtered.OrderBy(t => t.priority).ToList();
                    break;
                case 4: // Priority (High to Low)
                    filtered = filtered.OrderByDescending(t => t.priority).ToList();
                    break;
            }

            var groups = filtered
                .GroupBy(todo => Projects.FirstOrDefault(p => p.Id == todo.ProjectId)?.Name ?? "No Project")
                .Select(g => new ToDoGroup(g.Key, g.OrderBy(t => t.name ?? "").ToList())) // <- Important fix here
                .OrderBy(g => g.ProjectName)
                .ToList();

            GroupedToDos = new ObservableCollection<ToDoGroup>(groups);
            OnPropertyChanged(nameof(GroupedToDos));
        }

        public void GroupToDos()
        {
            var groups = ToDoList
                .GroupBy(todo => Projects.FirstOrDefault(p => p.Id == todo.ProjectId)?.Name ?? "No Project")
                .Select(g => new ToDoGroup(g.Key, g))
                .OrderBy(g => g.ProjectName)
                .ToList();

            GroupedToDos.Clear();
            foreach (var group in groups)
            {
                GroupedToDos.Add(group);
            }
        }



        public event PropertyChangedEventHandler? PropertyChanged;
        void OnPropertyChanged([CallerMemberName] string name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));


        public async Task ExportDataAsync(string filePath)
        {
            var data = new
            {
                Projects = this.Projects,
                ToDos = this.ToDoList
            };

            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(data, options);

            await File.WriteAllTextAsync(filePath, json);
        }

        public async Task ImportDataAsync(string filePath)
        {
            if (!File.Exists(filePath))
                return;

            string json = await File.ReadAllTextAsync(filePath);
            var data = JsonSerializer.Deserialize<ImportExportData>(json);

            if (data != null)
            {
                Projects = data.Projects ?? new List<Project>();
                ToDoList.Clear();

                foreach (var todo in data.ToDos ?? new List<ToDo>())
                {
                    ToDoList.Add(todo);
                }

                // Refresh views after import
                FilterToDos();
                OnPropertyChanged(nameof(Projects));
            }
        }

        // Helper class for deserialization
        private class ImportExportData
        {
            public List<Project>? Projects { get; set; }
            public List<ToDo>? ToDos { get; set; }
        }
    }


}
