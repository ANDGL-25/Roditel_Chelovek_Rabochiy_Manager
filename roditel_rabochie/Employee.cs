using System;
using System.Collections.Generic;
using System.Text;

namespace roditel_rabochie
{
    internal class Employee: Cheloveck
    {
            protected double Salary;           // зарплата
            protected DateTime EmploymentDate; // дата трудоустройства

            public double salary
            {
                get => Salary;
                set => Salary = value;
            }

            public DateTime employmentDate
            {
                get => EmploymentDate;
                set => EmploymentDate = value;
            }

            // Конструктор без параметров
            public Employee() : base()
            {
                this.Salary = 0;
                this.EmploymentDate = DateTime.Now;
                Console.WriteLine("Конструктор Employee без параметров");
            }

            // Конструктор с параметрами
            public Employee(string Name, DateTime BirthDate, double Salary, DateTime EmploymentDate)
                : base(Name, BirthDate)
            {
                this.Salary = Salary;
                this.EmploymentDate = EmploymentDate;
                Console.WriteLine("Конструктор Employee с параметрами");
            }

            // Реализация метода получения зарплаты
            public override double GetSalary()
            {
                return Salary;
            }

            // Метод для получения стажа работы
            public int GetExperience()
            {
                DateTime today = DateTime.Today;
                int experience = today.Year - EmploymentDate.Year;
                if (EmploymentDate.Date > today.AddYears(-experience)) experience--;
                return experience;
            }

            public override string ToString()
            {
                return base.ToString() + $", Должность: Сотрудник, Зарплата: {Salary} руб., Дата трудоустройства: {EmploymentDate.ToShortDateString()}, Стаж: {GetExperience()} лет";
            }
        }
    }
