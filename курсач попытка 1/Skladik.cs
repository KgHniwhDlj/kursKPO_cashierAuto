using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace курсач_попытка_1
{
    public class Skladik
    {
        public int id { get; set; }

        private string Название, Тип_продукта, Жанр;
        private int Количество;
        private double Скидки, Стоимость;

        public string название
        {
            get { return Название; }
            set { Название = value; }
        }

        public string тип_продукта
        {
            get { return Тип_продукта; }
            set { Тип_продукта = value; }
        }
        public double стоимость
        {
            get { return Стоимость; }
            set { Стоимость = value; }
        }
        public double действующие_скидки_на_продукт
        {
            get { return Скидки; }
            set { Скидки = value; }
        }
        public int количество
        {
            get { return Количество; }
            set { Количество = value; }
        }

        public string жанр
        {
            get { return Жанр; }
            set { Жанр = value; }
        }

        public Skladik() { }

        public Skladik(string название, string тип_продукта, double стоимость, double скидки, int количество, string жанр)
        {
            this.Название = название;
            this.Тип_продукта = тип_продукта;
            this.Стоимость = стоимость;
            this.Скидки = скидки;
            this.Количество = количество;
            this.Жанр = жанр;
        }
    }
}
