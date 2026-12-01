namespace Algorithms_and_Datastructures
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // MergeSort.Run();
            // InsertionSort.Run();
            // OptimizedMergeSort.Run();
            // BubbleSort.Run();
            // SelectionSort.Run();
            // HeapSort.Run();
            // QuickSort.Run();
            Console.WriteLine($"KMP Result: {KMP.Run("ABABDABACDABABCABAB", "ABABCABAB")}"); // Output: 10
        }
    }
}