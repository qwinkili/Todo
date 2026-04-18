using System.Collections.Generic;
using System.Linq;
using Todo.Entities;

namespace Desktop.Repository
{
    public static class UserRepository
    {
        private static List<UserModel> _users = new List<UserModel>();

        public static void Register(UserModel user)
        {
            if (user == null)
                throw new System.Exception("Пользователь не передан.");

            if (string.IsNullOrWhiteSpace(user.Name))
                throw new System.Exception("Имя не может быть пустым.");

            if (string.IsNullOrWhiteSpace(user.Email))
                throw new System.Exception("Почта не может быть пустой.");

            if (string.IsNullOrWhiteSpace(user.Password))
                throw new System.Exception("Пароль не может быть пустым.");

            bool userExists = _users.Any(u => u.Email.ToLower() == user.Email.ToLower());

            if (userExists)
                throw new System.Exception("Пользователь с такой почтой уже существует.");

            _users.Add(user);
        }

        public static UserModel Login(string email, string password)
        {
            UserModel user = _users.FirstOrDefault(u =>
                u.Email.ToLower() == email.ToLower() &&
                u.Password == password);

            if (user == null)
                throw new System.Exception("Неверная почта или пароль.");

            return user;
        }
    }
}