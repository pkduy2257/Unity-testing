using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace Week01_MemoryLab
{
    public static class BoxingLab
    {
        public static void Run()
        {
            const int n = 1_000_000;

            GC.Collect();
            long alloc1 = GC.GetAllocatedBytesForCurrentThread();
            var sw1= Stopwatch.StartNew();
            var arr = new ArrayList(n);
            for (int i = 0; i < n; i++) arr.Add(i);

            long sum1 = 0;
            for (int i = 0; i < n; i++) sum1 += (int)arr[i]!;
            sw1.Stop();
            long used1 = GC.GetAllocatedBytesForCurrentThread() - alloc1;

            GC.Collect();
            long alloc2 = GC.GetAllocatedBytesForCurrentThread();
            var sw2 = Stopwatch.StartNew();
            var list = new List<int>(n);
            for (int i = 0; i < n; i++) list.Add(i);

            long sum2 = 0;
            for (int i = 0; i < n; i++) sum2 += list[i];
            sw1.Stop();
            long used2 = GC.GetAllocatedBytesForCurrentThread() - alloc2;

            Console.WriteLine($"ArrayList : {sw1.Elapsed.TotalMilliseconds:N2} ms | RAM: {used1 / 1024.0 / 1024.0:N2} MB | sum={sum1}");
            Console.WriteLine($"List<int> : {sw2.Elapsed.TotalMilliseconds:N2} ms | RAM: {used2 / 1024.0 / 1024.0:N2} MB | sum={sum2}");
        }
    }
}
