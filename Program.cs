using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Globalization;
using System.Linq.Expressions;
using System.Dynamic;
using System.Runtime.CompilerServices;
using System.Runtime;
using System.IO;
using System.Diagnostics;
using System.Text;
namespace CsharpEssentials
{

    public static class CodeGenerator // класс создан для хранения статических методов только
    {
        public static int Get() // статический метод для постоянного доступа(без создания объекта класса)
        {
            return new Random().Next(1000, 9999);
        }
    }
    public class TwoFactorAuthentication // двухфакторная защита класс создали, должен содержать метод отправки кода на спец почту, поля пользователи и конструктор
    {
        private UserManager userManager { get; } // скрытое поле, чтоб никто не имел доступ к нему вне класса
        private void SendCode(object sender, UserRegisteredEventArgs e) // используем данный метод для отправки в делегат, его параметры указывать обязательно object sender, <формат события>
        {
            int usercode = CodeGenerator.Get(); // создаем переменную для создания рандомного числа, используя стат метод
            Console.WriteLine($"Код подтверждения: {usercode} отправлен на почту: {e.Email}"); // исп. переменную кода и доп инфу через переданную единицу в параметрах
        }
        public void TurnOn() // включение метода отправки кода на почту, так как метод включения личный(недоступен извне)
        {
            userManager.UserRegistered += SendCode;// можно через combine
        }
        public void TurnOff()
        {
            userManager.UserRegistered -= SendCode;
        }
        public TwoFactorAuthentication(UserManager userManager) // конструктор класса
        {
            this.userManager = userManager; //использую this так как одинаковые имена параметра и поля класса
        }
    }
    public class User // класс пользователя и его информации
    {
        public string Name;
        public string Email;
        public string Password;
        public User(string namem, string email, string password)
        {
            Name = namem;
            Email = email;
            Password = password;
        }
    }
    public class UserRegisteredEventArgs : EventArgs // создаем класс для передачи доп информации в параметрах - т.е. передадим только емейл, остальное мы спрячем теперь и дальше используем данный класс для передачи доп инфы
    {
        public readonly string Email;
        public UserRegisteredEventArgs(string address)
        {
            Email = address;
        }

    }
    public class UserManager
    {
        public event EventHandler<UserRegisteredEventArgs> UserRegistered;

        public List<User> Users { get; } = new List<User>();

        public void Register(User user) // 
        {
            Users.Add(user); // добавляем в список пользователя в параметрах
            UserRegistered?.Invoke(this, new UserRegisteredEventArgs(user.Email)); // вызов события а в параметрах указываем кто вызвал и доп информацию(класс)
        }
    }
    public class Advertisement // новый функционал добавляем - отправляем рекламу, нам нужен список пользователей, метод для отправки,конструктор
    {
        private UserManager userManager { get; } // список персонала
        private void SendAds(object sender, UserRegisteredEventArgs e) // используем данный метод для делегата
        {
            Console.WriteLine($"Последний день приобрести курс Технология Git по скидке. Отправлено на почту {e.Email}"); //для переданного параметра
        }
        public void TurnOn()
        {
            userManager.UserRegistered += SendAds;
        }
        public void TurnOff()
        {
            userManager.UserRegistered -= SendAds;
        }

        public Advertisement(UserManager usermanager)
        {
            userManager = usermanager;
        }
    }


    class Program
    {
        static void Main(string[] args)
        {
            User user = new User("Ivan Ivanov", "ivanov@yandex.ru", "123321");

            UserManager userManager = new UserManager();
            var advertisement = new Advertisement(userManager);
            advertisement.TurnOn();

            userManager.Register(user);
        }

    }
}