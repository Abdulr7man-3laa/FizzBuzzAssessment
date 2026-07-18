using FizzBuzzAssessment;

string test = """
    Mary had a little lamb
    Little lamb, little lamb
    Mary had a little lamb
    It's fleece was white as snow
    """;

FizzBuzzDetector fizzBuzz = new FizzBuzzDetector();

var result = fizzBuzz.GetOverlappings(test);

Console.WriteLine(result.Output);
Console.WriteLine(result.Count);