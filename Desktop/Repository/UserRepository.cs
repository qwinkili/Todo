using System;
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
                throw new Exception("Пользователь не передан.");

            if (string.IsNullOrWhiteSpace(user.Name))
                throw new Exception("Имя не может быть пустым.");

            if (string.IsNullOrWhiteSpace(user.Email))
                throw new Exception("Почта не может быть пустой.");

            if (string.IsNullOrWhiteSpace(user.Password))
                throw new Exception("Пароль не может быть пустым.");

            bool userExists = _users.Any(u => u.Email.ToLower() == user.Email.ToLower());

            if (userExists)
                throw new Exception("Пользователь с такой почтой уже существует.");

            user.Tasks.Add(new TaskModel(
                "Сделать лабораторную",
                "Нужно закончить лабораторную работу по WPF и проверить интерфейс.",
                DateTime.Now.AddDays(1),
                "Study"
            ));

            user.Tasks.Add(new TaskModel(
                "Купить продукты",
                "Купить молоко, хлеб, яйца и фрукты.",
                DateTime.Now.AddDays(2),
                "Personal"
            ));

            user.Tasks.Add(new TaskModel(
                "Подготовить отчет",
                "Собрать данные и подготовить отчет по проекту.",
                DateTime.Now.AddDays(3),
                "Work"
            ));

            _users.Add(user);
        }

        public static UserModel Login(string email, string password)
        {
            UserModel user = _users.FirstOrDefault(u =>
                u.Email.ToLower() == email.ToLower() &&
                u.Password == password);

            if (user == null)
                throw new Exception("Неверная почта или пароль.");

            return user;
        }
    }
}