using System.Collections.Generic;

namespace Todo.Entities
{
    public class UserModel
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }

        public List<TaskModel> Tasks { get; set; }

        public UserModel()
        {
            Tasks = new List<TaskModel>();
        }

        public UserModel(string name, string email, string password)
        {
            Name = name;
            Email = email;
            Password = password;
            Tasks = new List<TaskModel>();
        }
    }
}