using System;
using System.Collections.Generic;
using System.Linq;

namespace kacd6
{
    // Делегат для компаратора
    public delegate int PriorityQueueComparer<T>(T x, T y);

    public class MyPriorityQueue<T>
    {
        private T[] queue;
        private int size;
        private PriorityQueueComparer<T> comparator;

        // Конструктор по умолчанию
        public MyPriorityQueue()
        {
            queue = new T[11];
            size = 0;
            comparator = GetDefaultComparer();
        }

        // Конструктор с массивом
        public MyPriorityQueue(T[] a)
        {
            if (a == null)
                throw new ArgumentNullException(nameof(a));

            queue = new T[a.Length];
            size = 0;
            comparator = GetDefaultComparer();

            foreach (var item in a)
            {
                Add(item);
            }
        }

        // Конструктор с начальной ёмкостью
        public MyPriorityQueue(int initialCapacity)
        {
            if (initialCapacity < 1)
                throw new ArgumentException("Первоначальная вместимость должна быть не менее 1");

            queue = new T[initialCapacity];
            size = 0;
            comparator = GetDefaultComparer();
        }

        // Конструктор с ёмкостью и компаратором
        public MyPriorityQueue(int initialCapacity, PriorityQueueComparer<T> comparator)
        {
            if (initialCapacity < 1)
                throw new ArgumentException("Первоначальная вместимость должна быть не менее 1");

            queue = new T[initialCapacity];
            size = 0;
            this.comparator = comparator ?? GetDefaultComparer();
        }

        // Конструктор копирования
        public MyPriorityQueue(MyPriorityQueue<T> c)
        {
            if (c == null)
                throw new ArgumentNullException(nameof(c));

            queue = new T[c.queue.Length];
            Array.Copy(c.queue, queue, c.queue.Length);
            size = c.size;
            comparator = c.comparator;
        }

        // Получение компаратора по умолчанию
        private PriorityQueueComparer<T> GetDefaultComparer()
        {
            return (x, y) => Comparer<T>.Default.Compare(x, y);
        }

        // Просеивание вверх (для поддержания свойства кучи)
        private void SiftUp(int index)
        {
            while (index > 0)
            {
                int parent = (index - 1) / 2;
                if (comparator(queue[parent], queue[index]) <= 0)
                    break;

                Swap(parent, index);
                index = parent;
            }
        }

        // Просеивание вниз
        private void SiftDown(int index)
        {
            while (index * 2 + 1 < size)
            {
                int left = index * 2 + 1;
                int right = index * 2 + 2;
                int smallest = left;

                if (right < size && comparator(queue[right], queue[left]) < 0)
                    smallest = right;

                if (comparator(queue[index], queue[smallest]) <= 0)
                    break;

                Swap(index, smallest);
                index = smallest;
            }
        }

        // Обмен элементов
        private void Swap(int i, int j)
        {
            T temp = queue[i];
            queue[i] = queue[j];
            queue[j] = temp;
        }

        // Увеличение ёмкости
        private void EnsureCapacity()
        {
            if (size >= queue.Length)
            {
                int newCapacity;
                if (queue.Length < 64)
                {
                    newCapacity = queue.Length + 2;
                }
                else
                {
                    newCapacity = queue.Length + (queue.Length / 2);
                }

                Array.Resize(ref queue, newCapacity);
            }
        }

        // 6) Добавление элемента
        public void Add(T e)
        {
            if (e == null)
                throw new ArgumentNullException(nameof(e));

            EnsureCapacity();
            queue[size] = e;
            SiftUp(size);
            size++;
        }

        // 7) Добавление массива элементов
        public void AddAll(T[] a)
        {
            if (a == null)
                throw new ArgumentNullException(nameof(a));

            foreach (var item in a)
            {
                Add(item);
            }
        }

        // 8) Очистка очереди
        public void Clear()
        {
            Array.Clear(queue, 0, size);
            size = 0;
        }

        // 9) Проверка наличия элемента
        public bool Contains(object o)
        {
            if (o == null) return false;

            for (int i = 0; i < size; i++)
            {
                if (queue[i].Equals((T)o))
                    return true;
            }
            return false;
        }

        // 10) Проверка наличия всех элементов массива
        public bool ContainsAll(T[] a)
        {
            if (a == null)
                throw new ArgumentNullException(nameof(a));

            return a.All(item => Contains(item));
        }

        // 11) Проверка пустоты очереди
        public bool IsEmpty()
        {
            return size == 0;
        }

        // 12) Удаление указанного элемента
        public bool Remove(object o)
        {
            if (o == null) return false;

            for (int i = 0; i < size; i++)
            {
                if (queue[i].Equals((T)o))
                {
                    RemoveAt(i);
                    return true;
                }
            }
            return false;
        }

        // Удаление элемента по индексу
        private void RemoveAt(int index)
        {
            queue[index] = queue[size - 1];
            size--;
            SiftDown(index);
        }

        // 13) Удаление всех указанных элементов
        public bool RemoveAll(T[] a)
        {
            if (a == null)
                throw new ArgumentNullException(nameof(a));

            bool modified = false;
            foreach (var item in a)
            {
                if (Remove(item))
                    modified = true;
            }
            return modified;
        }

        // 14) Оставление только указанных элементов
        public bool RetainAll(T[] a)
        {
            if (a == null)
                throw new ArgumentNullException(nameof(a));

            bool modified = false;
            for (int i = size - 1; i >= 0; i--)
            {
                if (!a.Contains(queue[i]))
                {
                    RemoveAt(i);
                    modified = true;
                }
            }
            return modified;
        }

        // 15) Получение размера
        public int Size()
        {
            return size;
        }

        // 16) Преобразование в массив
        public object[] ToArray()
        {
            object[] result = new object[size];
            Array.Copy(queue, result, size);
            return result;
        }

        // 17) Преобразование в типизированный массив
        public T[] ToArray(T[] a)
        {
            if (a == null)
            {
                a = new T[size];
            }
            else if (a.Length < size)
            {
                a = new T[size];
            }

            Array.Copy(queue, a, size);
            if (a.Length > size)
                a[size] = default(T);

            return a;
        }

        // 18) Получение элемента из головы без удаления
        public T Element()
        {
            if (size == 0)
                throw new InvalidOperationException("массив пуст");

            return queue[0];
        }

        // 19) Попытка добавления элемента
        public bool Offer(T obj)
        {
            try
            {
                Add(obj);
                return true;
            }
            catch
            {
                return false;
            }
        }

        // 20) Безопасное получение элемента из головы
        public T Peek()
        {
            return size == 0 ? default(T) : queue[0];
        }

        // 21) Извлечение элемента из головы
        public T Poll()
        {
            if (size == 0)
                return default(T);

            T result = queue[0];
            RemoveAt(0);
            return result;
        }

        // Для отладки - вывод содержимого
        public void Print()
        {
            Console.Write("массив: ");
            for (int i = 0; i < size; i++)
            {
                Console.Write(queue[i] + " ");
            }
            Console.WriteLine();
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            // 1. Тест конструктора по умолчанию
            Console.WriteLine("\n1. Тест конструктора по умолчанию:");
            var queue1 = new MyPriorityQueue<int>();
            queue1.Add(5);
            queue1.Add(2);
            queue1.Add(8);
            queue1.Print(); // Должно показать элементы в порядке кучи

            // 2. Тест конструктора с массивом
            Console.WriteLine("\n2. Тест конструктора с массивом:");
            int[] testArray = { 10, 3, 7, 1, 9 };
            var queue2 = new MyPriorityQueue<int>(testArray);
            queue2.Print();


            Console.WriteLine("\n3. Тест конструктора с ёмкостью:");
            var queue3 = new MyPriorityQueue<string>(5);
            queue3.Add("apple");
            queue3.Add("banana");
            queue3.Add("cherry");
            queue3.Print();

            Console.WriteLine("\n4. Тест с кастомным компаратором:");
            PriorityQueueComparer<string> reverseComparer = (x, y) => string.Compare(y, x);
            var queue4 = new MyPriorityQueue<string>(10, reverseComparer);
            queue4.Add("zebra");
            queue4.Add("apple");
            queue4.Add("monkey");
            queue4.Print();

            Console.WriteLine("\n5. Тест конструктора копирования:");
            var queue5 = new MyPriorityQueue<int>(queue2);
            queue5.Print();

            Console.WriteLine("\n6. Тест методов добавления:");
            var queue6 = new MyPriorityQueue<int>();
            queue6.AddAll(new int[] { 15, 3, 10 });
            Console.WriteLine("После AddAll:");
            queue6.Print();
            Console.WriteLine("Offer(7): " + queue6.Offer(7));
            queue6.Print();

            Console.WriteLine("\n7. Тест методов проверки:");
            Console.WriteLine("IsEmpty: " + queue6.IsEmpty());
            Console.WriteLine("Size: " + queue6.Size());
            Console.WriteLine("Contains 10: " + queue6.Contains(10));
            Console.WriteLine("ContainsAll [3,7]: " + queue6.ContainsAll(new int[] { 3, 7 }));

            Console.WriteLine("\n8. Тест методов удаления:");
            Console.WriteLine("Remove 3: " + queue6.Remove(3));
            queue6.Print();
            Console.WriteLine("RemoveAll [7,15]: " + queue6.RemoveAll(new int[] { 7, 15 }));
            queue6.Print();

            Console.WriteLine("\n9. Тест методов извлечения:");
            var queue7 = new MyPriorityQueue<int>(new int[] { 20, 10, 30, 5 });
            queue7.Print();
            Console.WriteLine("Peek: " + queue7.Peek());
            Console.WriteLine("элемент: " + queue7.Element());
            Console.WriteLine("Poll: " + queue7.Poll());
            queue7.Print();

            Console.WriteLine("\n10. Тест RetainAll:");
            var queue8 = new MyPriorityQueue<int>(new int[] { 1, 2, 3, 4, 5, 6 });
            queue8.Print();
            Console.WriteLine("RetainAll [2,4,6]: " + queue8.RetainAll(new int[] { 2, 4, 6 }));
            queue8.Print();

            Console.ReadKey();
        }
    }
}