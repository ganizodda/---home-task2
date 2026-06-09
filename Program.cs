//Task1
// void even(int a)
// {
//     int cnt1 = 0;
//     for(; a > 0; a /= 10)
//     {
//         int evn = a%10;
//         if(evn%2 == 0)
//         {
//             cnt1++;
//         }
//     }
//     Console.WriteLine("Even: "+ cnt1);
// }
// void odd(int a)
// {
//     int cnt2 = 0;
//     for(; a > 0; a /= 10)
//     {
//         int oddd = a%10;
//         if(oddd%2 != 0)
//         {
//             cnt2++;
//         }
//     }
//     Console.WriteLine("Odd: "+ cnt2);
// }
// void digit(int a)
// {
//     int cnt3 = 0;
//     for(; a > 0; a /= 10)
//     {
//         cnt3++;
//     }
//     System.Console.WriteLine("Digit: "+cnt3);
// }
// void sum(int a)
// {
//     int cnt4 = 0;
//     for(; a > 0; a /= 10)
//     {
//         int s = a%10;
//         cnt4 += s;
//     }
//     System.Console.WriteLine("Sum: "+cnt4);
// }
// int a = Convert.ToInt32(Console.ReadLine());
// even(a);
// odd(a);
// digit(a);
// sum(a);






//Task2
// int sum(int a, int b)
// {
//     return a+b;
// }
// int tarh(int a, int b)
// {
//     return a-b;
// }
// int zarb(int a, int b)
// {
//     return a*b;
// }
// int taqsim(int a, int b)
// {
//     return a/b;
// }

// int a = Convert.ToInt32(Console.ReadLine());
// int b = Convert.ToInt32(Console.ReadLine());
// System.Console.WriteLine("Add: "+sum(a, b));
// System.Console.WriteLine("Subtract: "+tarh(a, b));
// System.Console.WriteLine("Multiply: "+zarb(a, b));
// System.Console.WriteLine("Division: "+taqsim(a, b));





//task3
// int max(int a)
// {
//     int maxx = 0;
//     for (; a > 0; a /= 10)
//     {
//         int max2 = a % 10;
//         if (max2 > maxx)
//         {
//             maxx = max2;
//         }
//     }
//     return maxx;
// }
// int min(int a)
// {
//     int minn = 9;
//     for (; a > 0; a /= 10)
//     {
//         int min2 = a % 10;
//         if (min2 < minn)
//         {
//             minn = min2;
//         }
//     }
//     return minn;
// }

// int a = Convert.ToInt32(Console.ReadLine());
// System.Console.WriteLine(min(a) + " + " +max(a)+" = "+(min(a)+max(a)));




//task4
// static int Pow(int x, int y)
//     {
//         int result = 1;
//         for (int i = 0; i < y; i++)
//         {
//             result *= x;
//         }
//         return result;
//     }
// int x = Convert.ToInt32(Console.ReadLine());
// int y = Convert.ToInt32(Console.ReadLine());
// Console.WriteLine(Pow(x, y)); 






//Task5
// void daraja(ref int a , ref int b)
// {
//     int n  = a;
//     a = b;
//     b = n;
// }
// int a = Convert.ToInt32(Console.ReadLine());
// int b = Convert.ToInt32(Console.ReadLine());
// daraja(ref a , ref b);
// System.Console.WriteLine(a);
// System.Console.WriteLine(b);






//task6
// void  Divisors(int a)
//     {
//         for (int i = 1; i <= a; i++)
//         {
//             if(a%i == 0)
//         {
//             Console.Write(i+" ");
//         }
//         }
//     }
//     int a = Convert.ToInt32(Console.ReadLine());
// Divisors(a); 




//task8
// void min(int a,int b,int c,int d)
// {
//     int min1 = Math.Min(a , b);
//     int min2 = Math.Min(c , d);
//     int minn = Math.Min(min1 , min2);
//     System.Console.WriteLine(minn);
// }
// int a = Convert.ToInt32(Console.ReadLine());
// int b = Convert.ToInt32(Console.ReadLine());
// int c = Convert.ToInt32(Console.ReadLine());
// int d = Convert.ToInt32(Console.ReadLine());
// min(a, b, c, d );







//task9
// void min( int a , int b)
// {
//     if(a > b)
//     {
//         System.Console.WriteLine(b);
//     }
//     else System.Console.WriteLine(a);
// }
// int a = Convert.ToInt32(Console.ReadLine());
// int b = Convert.ToInt32(Console.ReadLine());
// min( a , b);





//task10
// void max( int a , int b)
// {
//     if(a < b)
//     {
//         System.Console.WriteLine(b);
//     }
//     else System.Console.WriteLine(a);
// }
// int a = Convert.ToInt32(Console.ReadLine());
// int b = Convert.ToInt32(Console.ReadLine());
// max( a , b);