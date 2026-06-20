 LinkedList<string> stations = new LinkedList<string>();
var ayat = stations.AddFirst("Ayat");
var meganagna = stations.AddFirst("Meganagna");
var torHailoch = stations.AddLast("Tor Hailoch");
var targetNode = meganagna;
var targetNode1 = ayat;
if (targetNode != null)
{
    stations.AddAfter(targetNode, "Mexico");
}

if (targetNode1 != null)
{
    stations.AddBefore(targetNode1, "Samit");
}
foreach (var item in stations)
{
    Console.WriteLine(item);
}
DateTime now = DateTime.Now;
DateTime specificDate = new DateTime(2025, 11, 27);
Console.WriteLine(now);
DateTime future = now.AddDays(10);
DateTime sub = now.AddDays(-5);
Console.WriteLine(sub);
Console.WriteLine(future);
DateTime past = now.AddMonths(-1);
Console.WriteLine(past);
TimeSpan duration = new TimeSpan(3, 40, 40);
Console.WriteLine(duration);
DateTime afterDuration = now.Add(duration);
Console.WriteLine(afterDuration);

