namespace roditel_rabochie
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Демонстрация работы классов ===\n");

            // Создание сотрудника
            Console.WriteLine("--- Создание сотрудника ---");
            Employee employee = new Employee(
                "Иван Петров",
                new DateTime(1990, 5, 15),
                50000,
                new DateTime(2020, 3, 1)
            );
            Console.WriteLine($"\nИнформация о сотруднике:\n{employee}");
            Console.WriteLine($"Зарплата сотрудника: {employee.GetSalary()} руб.\n");

            // Создание менеджера
            Console.WriteLine("--- Создание менеджера ---");
            Manager manager = new Manager(
                "Анна Сидорова",
                new DateTime(1985, 8, 20),
                500,
                new DateTime(2018, 6, 15)
            );
            Console.WriteLine($"\nИнформация о менеджере:\n{manager}");
            Console.WriteLine($"Зарплата менеджера (по умолчанию 160 часов): {manager.GetSalary()} руб.");

            // Демонстрация расчета зарплаты менеджера за разное количество часов
            Console.WriteLine($"\n--- Расчет зарплаты менеджера за разное количество часов ---");
            int[] hoursWorked = { 120, 160, 180, 200 };
            foreach (int hours in hoursWorked)
            {
                Console.WriteLine($"За {hours} часов: {manager.GetSalary(hours)} руб.");
            }

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}