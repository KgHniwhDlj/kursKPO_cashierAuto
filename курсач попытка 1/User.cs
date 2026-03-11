using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace курсач_попытка_1
{
    public class User
    {
        public int id {  get; set; }

        private string Имя, Почта, Логин, Парль, Должность;

        public string имя {
            get { return Имя;  }
            set { Имя = value; }
        }

        public string логин
        {
            get { return Логин; }
            set { Логин = value; }
        }
        public string должность {
            get { return Должность; }
            set { Должность = value; }
        }
        public string почта {
            get { return Почта; }
            set { Почта = value; }
        }
        public string парль
        {
            get { return Парль; }
            set { Парль = value; }
        }

        public static User CurrentUser { get; set; } // статическое свойство для хранения текущего пользователя 

        public User() { }

        public User(string логин, string парль, string имя, string почта, string должность)
        {
            this.Логин = логин;
            this.Парль = парль;
            this.Имя = имя;
            this.Почта = почта;
            this.Должность = должность;
        }
    }
}
