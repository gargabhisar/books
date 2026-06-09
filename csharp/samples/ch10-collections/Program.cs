// Chapter 10: Arrays and Collections
// Run: dotnet run --project ch10-collections

Console.WriteLine("=== Word frequency ===");
string sentence = "the cat sat on the mat the cat";
var frequency = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
foreach (string word in sentence.Split(' ', StringSplitOptions.RemoveEmptyEntries))
{
    frequency.TryGetValue(word, out int count);
    frequency[word] = count + 1;
}
foreach (var (word, count) in frequency.OrderByDescending(kv => kv.Value))
    Console.WriteLine($"  {word}: {count}");

Console.WriteLine();

Console.WriteLine("=== Remove duplicates with HashSet ===");
var numbers = new List<int> { 3, 1, 4, 1, 5, 9, 2, 6, 5 };
var unique = new HashSet<int>(numbers);
Console.WriteLine($"Original ({numbers.Count}): {string.Join(", ", numbers)}");
Console.WriteLine($"Unique ({unique.Count}):   {string.Join(", ", unique)}");

Console.WriteLine();

Console.WriteLine("=== Student grades (Dictionary + List) ===");
var grades = new Dictionary<string, List<int>>
{
    ["Alice"] = [90, 85, 92],
    ["Bob"] = [78, 88],
    ["Carol"] = [95, 97, 91]
};
foreach (var (student, scores) in grades)
{
    double avg = scores.Average();
    Console.WriteLine($"  {student}: avg {avg:F1} ({string.Join(", ", scores)})");
}

Console.WriteLine();

Console.WriteLine("=== Stack undo demo ===");
var undo = new Stack<string>();
undo.Push("typed hello");
undo.Push("typed world");
undo.Push("deleted space");
Console.WriteLine($"Undo: {undo.Pop()}");
Console.WriteLine($"Undo: {undo.Pop()}");
