//По сортировкам в C# (конец 2 семестра)
using System;
using System.Diagnostics;

class SortingAlgorithmsLaba4
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello! Выберите алгоритм сортировки:");
        Console.WriteLine("1. Сортировка пузырьком");
        Console.WriteLine("2. Сортировка вставками");
        Console.WriteLine("3. Сортировка выбором");
        Console.WriteLine("4. Быстрая сортировка");
        Console.WriteLine("5. Сортировка слиянием");
        Console.Write("Введите число: ");

        try
        {
            int choice = int.Parse(Console.ReadLine());
            if (choice < 1 || choice > 5)
                throw new ArgumentException("Неверный номер алгоритма");

            int[] sizes = { 10, 100, 1000, 10000 };
            foreach (int size in sizes)
            {
                Console.WriteLine($"\n-- Размер массива: {size} элементов --");
                int[] originalArray = GenerateRandomArray(size);
                int[] arrayToSort = new int[originalArray.Length];
                Array.Copy(originalArray, arrayToSort, originalArray.Length);

                // Вывод исходного массива (если размер <= 100)
                if (size <= 100)
                {
                    Console.WriteLine("\nИсходный массив:");
                    PrintArray(originalArray);
                }
                // инициализируем таймер
                var stopwatch = Stopwatch.StartNew();

                // Выбор алгоритма сортировки
                switch (choice)
                {
                    case 1:
                        BubbleSort(arrayToSort);
                        break;
                    case 2:
                        InsertionSort(arrayToSort);
                        break;
                    case 3:
                        SelectionSort(arrayToSort);
                        break;
                    case 4:
                        QuickSort(arrayToSort, 0, arrayToSort.Length - 1);
                        break;
                    case 5:
                        MergeSort(arrayToSort, 0, arrayToSort.Length - 1);
                        break;
                }
                stopwatch.Stop();
                Console.WriteLine($"Время сортировки: {stopwatch.ElapsedMilliseconds} мс"); // останавливаем таймер после выполнения и выводим время

                // Вывод отсортированного массива (если размер <= 100)
                if (size <= 100)
                {
                    Console.WriteLine($"\nМассив после сортировки:");
                    PrintArray(arrayToSort);
                }
                Console.WriteLine("Сортировка завершена");
            }
        }
        catch (FormatException)
        {
            Console.WriteLine("Ошибка: введите число от 0 до 5!");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Произошла ошибка: {ex.Message}");
        }
    }

    // генератор случайного массива
    static int[] GenerateRandomArray(int size)
    {
        Random random = new Random();
        int[] array = new int[size];
        for (int i = 0; i < size; i++)
        {
            array[i] = random.Next(-1000, 1000);
        }
        return array;
    }

    // вывод массива
    static void PrintArray(int[] array)
    {
        Console.Write("[");
        for (int i = 0; i < array.Length; i++)
        {
            Console.Write(array[i]);
            if (i < array.Length - 1)
                Console.Write(", ");
            if (i > 0 && i % 10 == 0) // перенос строки каждые 10 элементов
                Console.WriteLine();
        }
        Console.WriteLine("]");
    }

    // сортировка пузырьком
    static void BubbleSort(int[] array)
    {
        for (int i = 0; i < array.Length - 1; i++)
        {
            for (int j = 0; j < array.Length - i - 1; j++)
            {
                if (array[j] > array[j + 1])
                {
                    int temp = array[j];
                    array[j] = array[j + 1];
                    array[j + 1] = temp;
                }
            }
        }
    }

    // сортировка вставками
    static void InsertionSort(int[] array)
    {
        for (int i = 1; i < array.Length; i++)
        {
            int key = array[i];
            int j = i - 1;

            // сдвигаем элементы больше текущего вправо
            while (j >= 0 && array[j] > key)
            {
                array[j + 1] = array[j];
                j--;
            }
            array[j + 1] = key;
        }
    }

    // сортировка выбором
    static void SelectionSort(int[] array)
    {
        for (int i = 0; i < array.Length - 1; i++)
        {
            // ищем минимальный элемент в неотсортированной части
            int minIndex = i;
            for (int j = i + 1; j < array.Length; j++)
            {
                if (array[j] < array[minIndex])
                    minIndex = j;
            }

            // замена минимального элемента с первым неотсортированным
            int temp = array[minIndex];
            array[minIndex] = array[i];
            array[i] = temp;
        }
    }
    // быстрая сортировка
    static void QuickSort(int[] array, int left, int right)
    {
        if (left < right)
        {
            int pivotIndex = Partition(array, left, right);
            QuickSort(array, left, pivotIndex - 1);
            QuickSort(array, pivotIndex + 1, right);
        }
    }

    // быстрая сортировка, разделение массива
    static int Partition(int[] array, int left, int right)
    {
        int pivot = array[right];
        int i = left - 1;

        for (int j = left; j < right; j++)
        {
            if (array[j] <= pivot)
            {
                i++;
                // "обмениваем" элементы
                int temp = array[i];
                array[i] = array[j];
                array[j] = temp;
            }
        }

        // ставим "опорный" элемент на правильную позицию
        int temp2 = array[i + 1];
        array[i + 1] = array[right];
        array[right] = temp2;

        return i + 1;
    }
    // сортировка слиянием
    static void MergeSort(int[] array, int left, int right)
    {
        if (left < right)
        {
            int middle = (left + right) / 2;
            MergeSort(array, left, middle);
            MergeSort(array, middle + 1, right);
            Merge(array, left, middle, right);
        }
    }

    // доп. метод для слияния
    static void Merge(int[] array, int left, int middle, int right)
    {
        int n1 = middle - left + 1;
        int n2 = right - middle;

        // "временные" массивы
        int[] leftArray = new int[n1];
        int[] rightArray = new int[n2];

        Array.Copy(array, left, leftArray, 0, n1);
        Array.Copy(array, middle + 1, rightArray, 0, n2);

        int i = 0, j = 0;
        int k = left;

        // слияние временных массивов обратно в основной
        while (i < n1 && j < n2)
        {
            if (leftArray[i] <= rightArray[j])
            {
                array[k] = leftArray[i];
                i++;
            }
            else
            {
                array[k] = rightArray[j];
                j++;
            }
            k++;
        }

        // копируем оставшиеся элементы leftArray
        while (i < n1)
        {
            array[k] = leftArray[i];
            i++;
            k++;
        }

        // копируем оставшиеся элементы rightArray
        while (j < n2)
        {
            array[k] = rightArray[j];
            j++;
            k++;
        }
    }
}