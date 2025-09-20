using System.ComponentModel;

namespace ISPRO_Fedotova_ISP_232_Lab4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //int[] numbers = [12, 34, 54, 56, 67, 87];
            //int[] numbers2 = { 12, 34, 54, 56, 67, 87 };
            //int[] numbers3 = new int[] { 12, 34, 54, 56, 67, 87 };
            //int[] numbers4 = new[] { 12, 34, 54, 56, 67, 87 };
            //int[] numbers5 = new int[6] { 12, 34, 54, 56, 67, 87 };
            //foreach (var i in numbers) {
            //    Console.WriteLine(i);
            //}
            //numbers[0] = 345;
            //Console.WriteLine(numbers.Length);
            //Console.WriteLine(numbers[^1]);

            //dynamic[] text = [3, 4, 4.2, 'd', "text"];
            //object[] text1 = [3, 4, 4.2, 'd', "text"];

            //List<string> people = ["Денис", "Антон", "Богдан"];
            //List<string> people2 = new List<string> { "Денис", "Антон", "Богдан" };
            //Console.WriteLine(people.Count);
            //people.Add("Андрей");
            //people.Clear();
            //people.Insert(0, "");
            //people.Remove("Богдан");
            //people.RemoveAt(0);

            //int[] numbers = [-1, -2, -3, 4, 5, -6, 0, 43, 56, -34, 12, 45, -102, 76, -45, 96, -4, -3, 5, 76, -6, -8, 2, 0, 5, -9];

            //int result = 0;
            //foreach (int number in numbers)
            //{
            //    if (number > 0)
            //        result++;
            //}
            //Console.WriteLine($"Число элементов больше нуля: {result}");

            //int result1 = 0;
            //int j = numbers.Length;
            //int ind = 0;
            //while (j > 0)
            //{
            //    if (numbers[ind] > 0)
            //        result1++;
            //    j--;
            //    ind++;
            //}
            //Console.WriteLine($"Число элементов больше нуля: {result1}");

            //int result2 = 0;
            //for (int i = numbers.Length, j1 = 0; i > 0; i--, j1++)
            //{
            //    if (numbers[j1] > 0)
            //        result2++;
            //}
            //Console.WriteLine($"Число элементов больше нуля: {result2}");

            //int[] numbers = [-1, -2, -3, 4, 5, -6, 0, 43, 56, -34, 12, 45, -102, 76, -45, 96, -4, -3, 5, 76, -6, -8, 2, 0, 5, -9];
            //int n = numbers.Length;
            //int k = n / 2;
            //int temp;
            //for (int i = 0; i < k; i++) {
            //    temp = numbers[i];
            //    numbers[i] = numbers[n - i - 1];
            //    numbers[n - i - 1] = temp;
            //}

            //foreach (int i in numbers) {
            //    Console.WriteLine($"{i} \t");
            //}

            //int[] nums = [54, 7, -41, 2, 4, 2, 89, 33, -5, 12];
            //int temp;
            //for (int i = 0; i < nums.Length - 1; i++) {
            //    for (int j = i + 1; j < nums.Length; j++) {
            //        if (nums[i] > nums[j]) {
            //            temp = nums[i];
            //            nums[i] = nums[j];
            //            nums[j] = temp;
            //        }
            //    }
            //}
            //Console.WriteLine("Вывод отсортированного массива");
            //for (int i = 0; i < nums.Length; i++) {
            //    Console.WriteLine(nums[i]);

            //Задание 1
            string[] objects = ["sword", "shield", "potion", "sword", "potion", "potion"];

            //Задание 2
            Console.WriteLine("Задание 2");
            Console.WriteLine();
            int[] points = [10, 20, 15, 30, 25];
            int counter = 0;
            foreach (int num in points) {
                counter += num;
            }
            Console.WriteLine($"Общее количество очков: {counter}.");
            Console.WriteLine();

            //Задание 3
            Console.WriteLine("Задание 3");
            Console.WriteLine();
            int[] numbers = [1, 3, 7, 2, 5];
            int max_elem = 0;
            foreach (int number in numbers) {
                if (max_elem < number)
                    max_elem = number;
            }
            Console.WriteLine($"Максимальный элемент: {max_elem}.");
            Console.WriteLine();

            //Задание 4
            Console.WriteLine("Задание 4");
            Console.WriteLine();
            int[] Numbers = [1, 2, 3, 4, 5];
            int even_count = 0;
            int uneven_count = 0;
            foreach (int Number in Numbers) {
                if (Number % 2 == 0)
                {
                    even_count++;
                }
                else {
                    uneven_count++;
                }
            }
            Console.WriteLine($"Количество четных чисел - {even_count}; количество нечётных чисел - {uneven_count}.");
            Console.WriteLine();

            //Задание 5
            Console.WriteLine("Задание 5");
            Console.WriteLine();
            int[] level_time = [120, 95, 110, 105, 100];
            int min_time = level_time[0];
            foreach (int time in level_time) {
                if (time < min_time)
                    min_time = time;
            }
            Console.WriteLine($"Самое быстрое время: {min_time} секунд.");
            Console.WriteLine();

            //Задание 6
            Console.WriteLine("Задание 6");
            Console.WriteLine();
            int count_loss = 0;
            int count_win = 0;
            string[] win_loss = ["win", "loss", "win", "win", "loss"];
            foreach (string value in win_loss) {
                if (value == "win")
                {
                    count_win++;
                }
                else {
                    count_loss++;
                }
            }
            Console.WriteLine($"Количество побед - {count_win}; количество поражений - {count_loss}.");
            Console.WriteLine();

            //Задание 7
            Console.WriteLine("Задание 7");
            Console.WriteLine();
            int[] points_1 = [15, 20, 25, 30, 10];
            int count = 0;
            foreach (int num in points_1)
            {
                count += num;
            }
            Console.WriteLine($"Среднее количество очкок: {count/points_1.Length}.");
            Console.WriteLine();

            //Задание 8
            Console.WriteLine("Задание 8");
            Console.WriteLine();
            List<string> inventory = ["Меч", "Ласточка", "Бомба", "Зелье Гром", "Ласточка"];
            Console.WriteLine("Изначальный инвентарь: ");
            foreach (string item in inventory)
            {
                Console.WriteLine(item);
            }
            for (int i = 0; i < inventory.Count; i++) {
                if (inventory[i] == "Ласточка")
                    inventory[i] = "Кошка";
            }
            Console.WriteLine();
            Console.WriteLine("Изменённый инвентарь: ");
            foreach (string thing in inventory)
            {
                Console.WriteLine(thing);
            }
            Console.WriteLine();

            //Задание 9
            Console.WriteLine("Задание 9");
            Console.WriteLine();
            List<string> companions = ["Garrus", "Tali", "Mordin", "Grunt", "Jack"];
            List<string> roles = ["Лидер команды", "Техник", "Биотик", "Солдат", "Поддержка"];
            for (int j = 0; j < companions.Count; j++) {
                Console.WriteLine($"{roles[j]}: {companions[j]}");
            }
        }
    }
}