using System.Collections;

namespace Assignment13;

class Program
{
    public static void ReverseArrayList(ArrayList list)
    {
        int left = 0;
        int right = list.Count - 1;

        while (left < right)
        {
            object temp = list[left];
            list[left] = list[right];
            list[right] = temp;

            left++;
            right--;
        }
    }

    public static List<int> EvenNumber(List<int> ls)
    {
        List<int> evenList=new List<int>();

        for (int i = 0; i < ls.Count; i++)
        {
            if (ls[i]%2==0)
            {
                evenList.Add(ls[i]);
            }
        }

        return evenList;
    }

    static void Main(string[] args)
    {

        #region Q1

        // Range<int> intRange = new Range<int>(10, 20);
        // Console.WriteLine("in range? " + intRange.IsInRange(15)); 
        // Console.WriteLine("Length: " + intRange.Length()); 
        //
        //
        // Range<double> doubleRange = new Range<double>(1.5, 5.5);
        // Console.WriteLine("in range? " + doubleRange.IsInRange(4.2)); 
        // Console.WriteLine("Length: " + doubleRange.Length()); 
        
        

        #endregion

        #region Q2

        // ArrayList arr = new ArrayList() { 1, 2, 3, 4, 5 };
        //
        // Console.WriteLine("Original ArrayList:");
        // foreach (var item in arr)
        // {
        //     Console.Write(item + " ");
        // }
        //
        // ReverseArrayList(arr);
        //
        // Console.WriteLine("\nReversed ArrayList:");
        // foreach (var item in arr)
        // {
        //     Console.Write(item + " ");
        // }

        #endregion

        #region Q3

        // List<int> l = new List<int>{1,2,3,4,5};
        //
        // List<int> ev = EvenNumber(l);
        //
        // foreach (int i in ev)
        // {
        //     Console.Write(i +" ");
        // }


        #endregion

        #region Q4

        // FixedSizeList<int> list = new FixedSizeList<int>(3);
        //
        // list.Add(10);
        // list.Add(20);
        // list.Add(30);
        //
        // Console.WriteLine("Element at index 1: " + list.Get(1));
        
        #endregion



    }
}