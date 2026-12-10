using System;
using System.Collections.Generic;
using System.Text;

namespace LabWork8
{
    public static class UserService
    {
        public static readonly List<User> Users = new List<User>
        {
            new User { Login = "admin", Password = "123", Role = "Администратор"},
            new User { Login = "user" , Password = "qwe", Role = "Пользователь"}
        };

        public static (bool isSuccess, string Message, string Role) Authenticate(string login, string password)
        {
            if (string.IsNullOrWhiteSpace(login) && string.IsNullOrWhiteSpace(password))
                return (false, "Заполните логин и пароль!", null);

            if (string.IsNullOrWhiteSpace(login))
                return (false, "Введите логин!", null);

            if (string.IsNullOrWhiteSpace(password))
                return (false, "Введите пароль!", null);

            var user = Users.FirstOrDefault(user => user.Login == login);
            if (user == null)
                return (false, "Пользователь с таким логином не найден!", null);

            if (user.Password != password)
                return (false, "Неверный пароль!", null);

            return (true, "Успешно!", user.Role);
        }
        
    }
}
