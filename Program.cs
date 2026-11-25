using CSV;
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Numerics;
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

            object a = new object();

            List<int> counts = new List<int>()
            {
                1_000_000, 2_000_000, 3_000_000,4_000_000,5_000_000,7_500_000,10_000_000,12_000_000,13_000_000,14_000_000,15_000_000,20_000_000,24_000_000,
                30_000_000,40_000_000,45_000_000,48_000_000,50_000_000,54_000_000,60_000_000,72_000_000,80_000_000,100_000_000
            };
            int batchSize = 1_000_000;
            string outputDir = "E:/csharp_course/outputData";

            //// 查第 N 筆示範
            //int count = 3_000_000;
            //string inputPath = $"E:/csharp_course/data/MOCK_DATA_{count}.csv";
            //string indexPath = Path.ChangeExtension(inputPath, ".json");
            //if (!File.Exists(indexPath) || File.GetLastWriteTime(indexPath) < File.GetLastWriteTime(inputPath))
            //    CSVHelper.BuildBatchIndex(inputPath, batchSize);
            //Dictionary<int, long> batchOffsets = JsonConvert.DeserializeObject<Dictionary<int, long>>(File.ReadAllText(indexPath))!;
            //int target = 1_100_000; // 0-based 資料編號（不含標題列）
            //int batchKey = target / batchSize * batchSize;
            //long position = batchOffsets[batchKey];
            //int offset = target - batchKey;
            //int c = 10;
            //List<string> result = getData(inputPath, position, offset, c);
            //result.ForEach(Console.WriteLine);

            // 有傳參數就只跑那個筆數（每個筆數各開一個行程，記憶體峰值才不會累積）
            List<int> runCounts = args.Length > 0 ? [int.Parse(args[0])] : counts;
            foreach (int count in runCounts)
            {
                string inputPath = $"E:/csharp_course/data/MOCK_DATA_{count}.csv";

                // 計算分批
                int batchCount = (int)Math.Ceiling((double)count / batchSize);

                double[] readTimes = new double[batchCount];
                double[] writeTimes = new double[batchCount];
                if (Directory.Exists($"{outputDir}/{count}"))
                {
                    Directory.Delete($"{outputDir}/{count}", true);
                }

                Stopwatch totalStopwatch = Stopwatch.StartNew();

                // 每批處理，同時最多 6 批
                await Parallel.ForAsync(0, batchCount, new ParallelOptions() { MaxDegreeOfParallelism = 6 }, (batchNumber, token) =>
                {
                    string outputPath = $"{outputDir}/{count}/MOCK_DATA_{count}.csv";

                    Stopwatch stopwatch = Stopwatch.StartNew();
                    List<DataModel> batch = CSVHelper.SeekRead<DataModel>(inputPath, batchNumber);
                    readTimes[batchNumber] = stopwatch.ElapsedMilliseconds / 1000.0;

                    stopwatch.Restart();
                    lock (a)
                    {
                        CSVHelper.OptimizeWrite(outputPath, batch);
                    }
                    writeTimes[batchNumber] = stopwatch.ElapsedMilliseconds / 1000.0;
                    return ValueTask.CompletedTask;
                }); // Parallel.For 會等全部的批次都做完才往下

                totalStopwatch.Stop();

                double readTimeMedium = readTimes.Medium(x => x);
                double writeTimeMedium = writeTimes.Medium(x => x);
                double totalTime = totalStopwatch.ElapsedMilliseconds / 1000.0;
                long peakMemoryMb = Process.GetCurrentProcess().PeakWorkingSet64 / 1024 / 1024;
                Console.WriteLine($"| {count.ToString("N0")} | {readTimeMedium} | {writeTimeMedium} | {totalTime} | {peakMemoryMb} |");
            }

            if (!Console.IsInputRedirected)
                Console.ReadKey();
        }

        static List<string> getData(string filePath, long position, int offset, int count)
        {
            List<string> result = new List<string>();
            using StreamReader streamReader = new StreamReader(filePath);
            streamReader.BaseStream.Seek(position, SeekOrigin.Begin);

            for (int i = 0; i < offset; i++)
            {
                if (streamReader.ReadLine() == null)
                    return result;
            }

            for (int i = 0; i < count; i++)
            {
                string? line = streamReader.ReadLine();
                if (line == null)
                    break;
                result.Add(line);
            }

            return result;
        }
    }
}
