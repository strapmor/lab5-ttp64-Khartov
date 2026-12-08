namespace lab5_ttp64_Khartov
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var rnd = new Random();
            MyArrayList<int> list = new MyArrayList<int>(0); // Сразу проверяем возможность создать нулевой лист

            // Добавляем элементы, отслеживаем значения полей и вызовы Grow()
            for (int i = 0; i < 10; i++)
            {
                list.Add(rnd.Next(100));
                Console.WriteLine($"Index: {i} Value: {list[i]} Count: {list.Count} Capacity: {list.Capacity}");
            }

            try
            {
                Console.WriteLine("Попытка некорректного вызова по индексу:");
                Console.WriteLine(list[-1]);
            }
            catch (IndexOutOfRangeException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(ex.ToString() + "\n");
                Console.ResetColor();
            }

            try
            {
                Console.WriteLine("Попытка создать List с ёмкостью -1:");
                var newlist = new MyArrayList<string>(-1);
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(ex.ToString() + "\n");
                Console.ResetColor();
            }

            list = new MyArrayList<int>(0);
            try
            {
                Console.WriteLine("Попытка удалить элемент в пустом листе: ");
                list.RemoveAt(0);
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(ex.ToString() + "\n");
                Console.ResetColor();
            }
            finally
            {
                list.Remove(123); // Такая строка исключения не даёт
            }

            list.Insert(list.Count, 67); // Господи, прости мя грешного

            try
            {
                Console.WriteLine("Попытка вставить элемент по индексу больше Count: ");
                list.Insert(list.Count + 1, 1);
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(ex.ToString() + "\n");
                Console.ResetColor();
            }

            try
            {
                Console.WriteLine("Попытка вставить элемент по индексу -1: ");
                list.Insert(-1, 1);
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(ex.ToString() + "\n");
                Console.ResetColor();
            }

            list.Add(1);
            list.RemoveAt(list.Count-1);
            foreach (int i in list)
            {
                Console.WriteLine(i);
            }

            try
            {
                Console.WriteLine("Попытка удалить элемент по индексу Count: ");
                list.RemoveAt(list.Count);
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(ex.ToString() + "\n");
                Console.ResetColor();
            }

            Console.WriteLine(list.IndexOf(-1));
        }
    }
}
