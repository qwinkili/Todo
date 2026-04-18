using System;

namespace Todo.Entities
{
    public class TaskModel
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime Date { get; set; }
        public bool IsCompleted { get; set; }
        public string Category { get; set; }

        public TaskModel()
        {
        }

        public TaskModel(string title, string description, DateTime date, string category, bool isCompleted = false)
        {
            Title = title;
            Description = description;
            Date = date;
            Category = category;
            IsCompleted = isCompleted;
        }
    }
}