using CSV;
using Newtonsoft.Json;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;

namespace ParallelProcessing
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            //Dictionary<int, long> batchOffsets = new Dictionary<int, long>()
            //{
            //    {0,0 },
            //    {100,100},
            //    {200,200},
            //    {300,300},
            //};


            //string str = JsonConvert.SerializeObject(batchOffsets);

            //var dict = JsonConvert.DeserializeObject<Dictionary<int, long>>(str);

            //object a = new object();

            List<int> counts = new List<int>()
            {
                1_000_000, 2_000_000, 3_000_000,4_000_000,5_000_000,7_500_000,10_000_000,12_000_000,13_000_000,14_000_000,15_000_000,20_000_000,24_000_000,
                30_000_000,40_000_000,45_000_000,48_000_000,50_000_000,54_000_000,60_000_000,72_000_000,80_000_000,100_000_000
            };
            int count = 3_000_000;
            int batchSize = 1_000_000;
            //foreach (var count in counts)
            //{
            string inputPath = $"E:/csharp_course/data/MOCK_DATA_{count}.csv";
            //string outputDir = "E:/csharp_course/outputData";
            //string a = CSVHelper.BuildBatchIndex(inputPath, batchSize);
            string indexPath = CSVHelper.BuildBatchIndex(inputPath, batchSize);
            Dictionary<int, long> batchOffsets = JsonConvert.DeserializeObject<Dictionary<int, long>>(File.ReadAllText(indexPath))!;
            List<string> lines = CSVHelper.ReadLinesFromPosition(inputPath, batchOffsets[batchSize], 10);
            //}

            //// 計算分批
            //int batchCount = (int)Math.Ceiling((double)count / batchSize);

            //double[] readTimes = new double[batchCount];
            //double[] writeTimes = new double[batchCount];
            //if (Directory.Exists($"{outputDir}/{count}"))
            //{
            //    Directory.Delete($"{outputDir}/{count}", true);
            //}

            //Stopwatch totalStopwatch = Stopwatch.StartNew();

            //// 每批處理，同時最多 6 批
            //await Parallel.ForAsync(0, batchCount, new ParallelOptions() { MaxDegreeOfParallelism = 6 }, (batchNumber, token) =>
            //{
            //    //string outputPath = $"{outputDir}/{count}/MOCK_DATA_{count}_{batchNumber + 1}.csv";
            //    string outputPath = $"{outputDir}/{count}/MOCK_DATA_{count}.csv";

            //    Stopwatch stopwatch = Stopwatch.StartNew();
            //    List<DataModel> batch = CSVHelper.Read<DataModel>(inputPath, batchNumber * batchSize, batchSize);
            //    readTimes[batchNumber] = stopwatch.ElapsedMilliseconds / 1000.0;

            //    stopwatch.Restart();
            //    //Mutex appMutex = new Mutex(false, "MutexPractice");
            //    //appMutex.WaitOne();
            //    //appMutex.ReleaseMutex();

            //    lock (a)
            //    {
            //        CSVHelper.WriteList(outputPath, batch);
            //    }
            //    writeTimes[batchNumber] = stopwatch.ElapsedMilliseconds / 1000.0;
            //    //batchNumber++;
            //    return ValueTask.CompletedTask;
            //}); // Parallel.For 會等全部的批次都做完才往下

            //totalStopwatch.Stop();

            //double readTimeMedium = readTimes.Medium(x => x);
            //double writeTimeMedium = writeTimes.Medium(x => x);
            //double totalTime = totalStopwatch.ElapsedMilliseconds / 1000.0;
            //Console.WriteLine($"| 筆數 | 總讀取時間 | 總寫入時間 | 總時間 |\n| {count.ToString("N0")} | {readTimeMedium} | {writeTimeMedium} | {totalTime} |");
            Console.ReadKey();
        }
    }
}
