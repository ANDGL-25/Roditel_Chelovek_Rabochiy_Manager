using System;
using System.Collections.Generic;
using System.Text;

namespace roditel_rabochie
{
    internal class Manager: Employee
    {
        protected double HourlyRate; // стоимость часа

        public double hourlyRate
        {
            get => HourlyRate;
            set => HourlyRate = value;
        }

        // Конструктор без параметров
        public Manager() : base()
        {
            this.HourlyRate = 0;
            Console.WriteLine("Конструктор Manager без параметров");
        }

        // Конструктор с параметрами
        public Manager(string Name, DateTime BirthDate, double HourlyRate, DateTime EmploymentDate)
            : base(Name, BirthDate, 0, EmploymentDate)
        {
            this.HourlyRate = HourlyRate;
            Console.WriteLine("Конструктор Manager с параметрами");
        }

        // Метод для расчета зарплаты по отработанным часам
        public double CalculateSalary(int hoursWorked)
        {
            return HourlyRate * hoursWorked;
        }

        // Переопределение метода получения зарплаты
        public override double GetSalary()
        {
            // Здесь можно реализовать логику по умолчанию
            // Например, считать, что менеджер отработал 160 часов в месяц
            return CalculateSalary(160);
        }

        // Перегруженный метод для получения зарплаты за конкретное количество часов
        public double GetSalary(int hoursWorked)
        {
            return CalculateSalary(hoursWorked);
        }

        public override string ToString()
        {
            return base.ToString().Replace("Сотрудник", "Менеджер") + $", Стоимость часа: {HourlyRate} руб.";
        }
    }
}
