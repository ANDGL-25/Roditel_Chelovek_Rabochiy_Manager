using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace roditel_rabochie
{
    internal abstract class Cheloveck
    {
        public string fio { get; set; }
        public DateTime data {  get; set; }

        public Cheloveck(string fio, DateTime data)
        {
            this.fio = fio;
            this.data = data;
        }

        protected Cheloveck()
        {
            this.fio = "";
            this.data = DateTime.Now;
            Console.WriteLine("Конструктор Person без параметров");
        }

        /// <summary>
        /// Возвращает возраст человека
        /// </summary>
        public int GetAge()
        {
            DateTime today = DateTime.Today;
            int age = today.Year - data.Year;
            if (data.Date > today.AddYears(-age))
            {
                age--;
            }
            return age;
        }


        public abstract double GetSalary();

        public override string ToString()
        {
            return $"Имя: {fio}, Дата рождения: {data.ToShortDateString()}, Возраст: {GetAge()}";
        }
    }

}
