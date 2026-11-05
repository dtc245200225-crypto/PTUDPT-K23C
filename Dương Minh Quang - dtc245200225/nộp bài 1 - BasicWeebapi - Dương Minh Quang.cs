using System.Threading.Channels;

var requested = args.Length == 1 && int.TryParse(args[0], out var selected)
    ? new[] { selected }
    : new[] { 1, 2, 3, 4, 5 };

foreach (var number in requested)
{
    Console.WriteLine($"\n=== MEP {number} ===");
    switch (number)
    {
        case 1:
            await RequestResponseAsync();
            break;
        case 2:
            OneWay();
            break;
        case 3:
            await QueueAsync();
            break;
        case 4:
            PublishSubscribe();
            break;
        case 5:
            await StreamingAsync();
            break;
        default:
            Console.WriteLine("Chọn số từ 1 đến 5.");
            break;
    }
}

static async Task RequestResponseAsync()
{
    Console.WriteLine("Client gửi yêu cầu chấm bài sub-1.");
    await Task.Delay(100);
    Console.WriteLine("Server trả lời: sub-1 đạt 8 điểm.");
}

static void OneWay()
{
    Console.WriteLine("Client gửi thông báo: người dùng vừa đăng nhập.");
    Console.WriteLine("Client không chờ response; server ghi nhận thông báo.");
}

static async Task QueueAsync()
{
    var queue = Channel.CreateUnbounded<string>();
    foreach (var job in new[] { "sub-1", "sub-2", "sub-3" })
        await queue.Writer.WriteAsync(job);
    queue.Writer.Complete();

    var workers = Enumerable.Range(1, 2).Select(async workerId =>
    {
        await foreach (var job in queue.Reader.ReadAllAsync())
        {
            Console.WriteLine($"Worker {workerId} nhận {job}.");
            await Task.Delay(80);
            Console.WriteLine($"Worker {workerId} chấm xong {job}.");
        }
    });
    await Task.WhenAll(workers);
    Console.WriteLine("Mỗi sub-x chỉ được một worker lấy khỏi queue.");
}

static void PublishSubscribe()
{
    var subscribers = new[] { "GradeService", "NotificationService", "AnalyticsService" };
    const string eventName = "SubmissionReceived";
    Console.WriteLine($"Publisher phát sự kiện {eventName}.");
    foreach (var service in subscribers)
        Console.WriteLine($"Subscriber {service} nhận {eventName}.");
}

static async Task StreamingAsync()
{
    Console.WriteLine("Server gửi các trạng thái theo thời gian: queued, grading, completed.");
    foreach (var state in new[] { "queued", "grading", "completed" })
    {
        await Task.Delay(80);
        Console.WriteLine($"Client nhận: {state}");
    }
}
