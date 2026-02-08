using System;

class Part01
{
    static void Main()
    {
        #region Problem 1 - Initialize 1D Array & IndexOutOfRangeException
        int[] arr1 = new int[3];
        int[] arr2 = { 1, 2, 3 };
        int[] arr3 = new int[] { 4, 5, 6 };

        for (int i = 0; i < arr1.Length; i++)
            arr1[i] = i + 10;

        foreach (int x in arr1)
            Console.WriteLine(x);

        // Console.WriteLine(arr1[5]); // IndexOutOfRangeException
        #endregion


        #region Question 1 - Default value of array elements
        // int    -> 0
        // bool   -> false
        // string -> null
        #endregion


        #region Problem 2 - Shallow Copy vs Deep Copy
        int[] original = { 1, 2, 3 };

        int[] shallowCopy = original;
        shallowCopy[0] = 99;

        int[] deepCopy = (int[])original.Clone();
        deepCopy[1] = 77;

        Console.WriteLine(original[0]); // 99
        Console.WriteLine(original[1]); // 2
        #endregion


        #region Question 2 - Array.Clone vs Array.Copy
        // Clone(): same size copy
        // Copy(): more control over source and destination
        #endregion


        #region Problem 3 - 2D Array Student Grades
        int[,] grades = new int[3, 3];

        for (int i = 0; i < 3; i++)
            for (int j = 0; j < 3; j++)
                grades[i, j] = (i + j) * 10;

        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
                Console.Write(grades[i, j] + " ");
            Console.WriteLine();
        }
        #endregion


        #region Question 3 - GetLength vs Length
        // Length: total elements
        // GetLength(dimension): length of specific dimension
        #endregion


        #region Problem 4 - Array Methods
        int[] numbers = { 5, 2, 9, 1 };

        Array.Sort(numbers);
        Array.Reverse(numbers);
        int index = Array.IndexOf(numbers, 5);

        int[] copied = new int[4];
        Array.Copy(numbers, copied, numbers.Length);

        Array.Clear(numbers, 0, 2);
        #endregion


        #region Question 4 - Array.Copy vs Array.ConstrainedCopy
        // ConstrainedCopy is safer (all or nothing)
        #endregion


        #region Problem 5 - for, foreach, while loops
        int[] loopArr = { 1, 2, 3, 4 };

        for (int i = 0; i < loopArr.Length; i++)
            Console.WriteLine(loopArr[i]);

        foreach (int x in loopArr)
            Console.WriteLine(x);

        int k = loopArr.Length - 1;
        while (k >= 0)
        {
            Console.WriteLine(loopArr[k]);
            k--;
        }
        #endregion


        #region Question 5 - Why foreach preferred
        // Read-only, safer, cleaner syntax
        #endregion


        #region Problem 6 - Defensive Coding
        int number;
        do
        {
            Console.Write("Enter positive odd number: ");
        }
        while (!int.TryParse(Console.ReadLine(), out number) || number <= 0 || number % 2 == 0);
        #endregion


        #region Question 6 - Input Validation Importance
        // Prevents crashes and invalid input
        #endregion


        #region Problem 7 - Print 2D Matrix
        int[,] matrix =
        {
            {1,2,3},
            {4,5,6}
        };

        for (int i = 0; i < matrix.GetLength(0); i++)
        {
            for (int j = 0; j < matrix.GetLength(1); j++)
                Console.Write(matrix[i, j] + "\t");
            Console.WriteLine();
        }
        #endregion


        #region Question 7 - Formatting 2D Output
        // Use tabs or alignment
        #endregion


        #region Problem 8 - Month using if & switch
        int month = 1;

        if (month == 1)
            Console.WriteLine("January");

        switch (month)
        {
            case 1:
                Console.WriteLine("January");
                break;
        }
        #endregion


        #region Question 8 - switch vs if
        // switch is better for many fixed values
        #endregion


        #region Problem 9 - Sort & Search
        int[] searchArr = { 3, 1, 4, 1, 5 };

        Array.Sort(searchArr);
        Console.WriteLine(Array.IndexOf(searchArr, 1));
        Console.WriteLine(Array.LastIndexOf(searchArr, 1));
        #endregion


        #region Question 9 - Time Complexity of Sort
        // O(n log n)
        #endregion


        #region Problem 10 - Sum using loops
        int sum1 = 0, sum2 = 0;

        for (int i = 0; i < searchArr.Length; i++)
            sum1 += searchArr[i];

        foreach (int x in searchArr)
            sum2 += x;

        Console.WriteLine(sum1);
        Console.WriteLine(sum2);
        #endregion


        #region Question 10 - for vs foreach efficiency
        // Almost same performance, foreach clearer
        #endregion
    }
}
