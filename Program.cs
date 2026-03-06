var httpClient = new HttpClient();

var response = await httpClient.GetAsync("https://fsn1-speed.hetzner.com/1GB.bin");
response.EnsureSuccessStatusCode();

await using var fs = File.Create("1GB.bin");
await response.Content.CopyToAsync(fs);

const int totalSeconds = 20;
const int barWidth = 40;

for (var second = 0; second <= totalSeconds; second++)
{
    var progress = (double)second / totalSeconds;
    var filled = (int)Math.Round(progress * barWidth);
    var percent = (int)Math.Round(progress * 100);

    var bar = $"Загружено [{new string('█', filled)}{new string('░', barWidth - filled)}]";
    var line = $"\r{bar} {percent,3}%";

    // PadRight стирает хвост предыдущей более длинной строки
    Console.Write(line.PadRight(Console.WindowWidth - 1));

    if (second < totalSeconds)
    {
        await Task.Delay(1000);
    }
}

Console.WriteLine();
