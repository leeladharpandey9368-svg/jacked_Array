using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace jacked_Array
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /* // create and display jacked array 
            int[][] arr = new int[3][];
            arr[0]=new int[]{ 1,2};
            arr[1]=new int[]{ 3,4,5};
            arr[2]=new int[]{ 6,7,8,9};
            for(int i=0;i<3;i++)
            {
                for (int j = 0; j < arr[i].Length; j++)
                {
                    Console.Write(arr[i][j] + " ");
                }
                Console.WriteLine();
            }*/

            /*  // WAp to to take input from user and display jacked array
              Console.WriteLine("Enter Row size:");
              int n=int.Parse(Console.ReadLine());
              int[][] arr = new int[n][];
              for (int i = 0; i < arr.Length; i++)
              {
                  Console.WriteLine("Enter the number of elements in row " + (i + 1) + ":");
                  int m = int.Parse(Console.ReadLine());
                  arr[i] = new int[m];
                  for(int j = 0; j < m; j++)
                  {
                      Console.WriteLine("Enter element " + (j + 1) + " of row " + (i + 1) + ":");
                      arr[i][j] = int.Parse(Console.ReadLine());
                  }
              }
              Console.WriteLine("Printing the jacked array:");
              for(int i = 0; i < arr.Length; i++)
              {
                  for (int j = 0; j < arr[i].Length; j++)
                  {
                      Console.Write(arr[i][j] + " ");
                  }
                  Console.WriteLine();
              }*/

            /*// find the sum of each element in jacked array
            Console.WriteLine("Enter a Row limit of jacked array:");
            int n = Convert.ToInt32(Console.ReadLine());
            int[][] arr = new int[n][];
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine("Enter the number of elements in row " + (i + 1) + ":");
                int m = Convert.ToInt32(Console.ReadLine());
                arr[i] = new int[m];
                for (int j = 0; j < m; j++)
                {
                    Console.WriteLine("Enter element " + (j + 1) + " of row " + (i + 1) + ":");
                    arr[i][j] = Convert.ToInt32(Console.ReadLine());
                }
              
            }
            int sum = 0;
            for (int i = 0; i < n; i++)
            {
                for(int j = 0; j < arr[i].Length; j++)
                {
                    sum += arr[i][j];
                }
            }
            Console.WriteLine("The sum of all elements in the jacked array is: " + sum);*/

            /*// find the largest and smallest element in jacked array
            Console.WriteLine("Enter a Row limit of jacked array:");
            int n = Convert.ToInt32(Console.ReadLine());
            int[][] arr = new int[n][];
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine("Enter the number of elements in row " + (i + 1) + ":");
                int m = Convert.ToInt32(Console.ReadLine());
                arr[i] = new int[m];
                for (int j = 0; j < m; j++)
                {
                    Console.WriteLine("Enter element " + (j + 1) + " of row " + (i + 1) + ":");
                    arr[i][j] = Convert.ToInt32(Console.ReadLine());
                }
            }
            int largest = arr[0][0];
            int smallest = arr[0][0];
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < arr[i].Length; j++)
                {
                    if (arr[i][j] > largest)
                    {
                        largest = arr[i][j];
                    }
                    if (arr[i][j] < smallest)
                    {
                        smallest = arr[i][j];
                    }
                }
            }
            Console.WriteLine("The largest element in the jacked array is: " + largest);
            Console.WriteLine("The smallest element in the jacked array is: " + smallest);*/

            /*// Wap to display each row seperately with respective row number in jacked array 
            Console.WriteLine("Enter a Row limit of jacked array:");
            int n = Convert.ToInt32(Console.ReadLine());
            int[][] arr = new int[n][];
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine("Enter the number of elements in row " + (i + 1) + ":");
                int m = Convert.ToInt32(Console.ReadLine());
                arr[i] = new int[m];
                for (int j = 0; j < m; j++)
                {
                    Console.WriteLine("Enter element " + (j + 1) + " of row " + (i + 1) + ":");
                    arr[i][j] = Convert.ToInt32(Console.ReadLine());
                }
            }
            for (int i = 0; i < n; i++)
            {
                Console.Write("Row " + (i + 1) + ": ");
                for (int j = 0; j < arr[i].Length; j++)
                {
                    Console.Write(arr[i][j] + " ");
                }
                Console.WriteLine();
            }*/

            /* // WAP of jacked array to findout the no of element in each row also calculate the sum of each row and display the result
             Console.WriteLine("Enter a Row limit of jacked array:");
             int n = Convert.ToInt32(Console.ReadLine());
             int[][] arr = new int[n][];
             int[] rowSums = new int[n];
             for (int i = 0; i < n; i++)
             {
                 Console.WriteLine("Enter the number of elements in row " + (i + 1) + ":");
                 int m = Convert.ToInt32(Console.ReadLine());
                 arr[i] = new int[m];
                 rowSums[i] = 0;
                 for (int j = 0; j < m; j++)
                 {
                     Console.WriteLine("Enter element " + (j + 1) + " of row " + (i + 1) + ":");
                     arr[i][j] = Convert.ToInt32(Console.ReadLine());
                     rowSums[i] += arr[i][j];
                 }
             }
             for (int i = 0; i < n; i++)
             {
                 Console.WriteLine("Row " + (i + 1) + " has " + arr[i].Length + " elements and their sum is: " + rowSums[i]);
             }*/

            /* // WAP find any element in jacked array if found display found else not found
             Console.WriteLine("Enter a Row limit of jacked array:");
             int n = Convert.ToInt32(Console.ReadLine());
             int[][] arr = new int[n][];
             for (int i = 0; i < n; i++)
             {
                 Console.WriteLine("Enter the number of elements in row " + (i + 1) + ":");
                 int m = Convert.ToInt32(Console.ReadLine());
                 arr[i] = new int[m];
                 for (int j = 0; j < m; j++)
                 {
                     Console.WriteLine("Enter element " + (j + 1) + " of row " + (i + 1) + ":");
                     arr[i][j] = Convert.ToInt32(Console.ReadLine());
                 }
             }
             Console.WriteLine("enter search element:");
             int search = Convert.ToInt32(Console.ReadLine());
             for(int i = 0;i < n; i++) {
                 for(int j = 0;j < arr[i].Length; j++) {
                     if(arr[i][j] == search) {
                         Console.WriteLine("Element found at position (" + i + ", " + j + ")");
                         return;
                     }
                 }
             }
             Console.WriteLine("Element not found");*/

           /* // supose there are 3 students and each student has different no of subject marks. WAP to store the marks of each student in jacked array and calculate the total marks of each student  and find % of marks of each student and display the result
            Console.WriteLine("Enter the number of students:"); 
            int numStudents = Convert.ToInt32(Console.ReadLine());
            int[][] marks = new int[numStudents][];
            double[] percentages = new double[numStudents];

            for (int i = 0; i < numStudents; i++)
            {
                Console.WriteLine("Enter the number of subjects for student " + (i + 1) + ":");
                int numSubjects = Convert.ToInt32(Console.ReadLine());
                marks[i] = new int[numSubjects];
                int total = 0;

                for (int j = 0; j < numSubjects; j++)
                {
                    Console.WriteLine("Enter mark for subject " + (j + 1) + " of student " + (i + 1) + ":");
                    marks[i][j] = Convert.ToInt32(Console.ReadLine());
                    total += marks[i][j];
                }

                percentages[i] = (double)total / numSubjects;
            }

            for (int i = 0; i < numStudents; i++)
            {
                Console.WriteLine("Student " + (i + 1) + ": Total Marks = " + marks[i].Sum() + ", Percentage = " + percentages[i].ToString("F2") + "%");
            }*/

        }
    }
}
