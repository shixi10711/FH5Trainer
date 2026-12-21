using System.Resources;

// 用法: BamlPack <输出.g.resources> <name=file> [<name=file> ...]
string outPath = args[0];
var keepAlive = new List<MemoryStream>();
using (var w = new ResourceWriter(outPath))
{
    for (int i = 1; i < args.Length; i++)
    {
        string[] kv = args[i].Split('=', 2);
        // 以 Stream 形式写入：WPF 的 ResourcePart.GetStream 要求资源是可读流，而不是 byte[]
        var ms = new MemoryStream();
        using (var fs = File.OpenRead(kv[1]))
        {
            fs.CopyTo(ms);
        }
        ms.Position = 0;
        w.AddResource(kv[0], ms);
        keepAlive.Add(ms);   // ResourceWriter 在 Generate 时才读取流，不能提前释放
        Console.WriteLine($"  + {kv[0]}  <- {kv[1]}");
    }
}
Console.WriteLine($"written: {outPath} ({new FileInfo(outPath).Length} bytes)");
