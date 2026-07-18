# FizzBuzz Assessment

My C# solution for the FizzBuzz string parsing assessment.

## Running the Application

Below is an example of the application running:

![Main Application Output](assets/Main.png)

To run the console application yourself, open a terminal in the root directory and run:
```bash
dotnet run --project FizzBuzzAssessment/FizzBuzzAssessment.csproj
```

## Running the Tests

Below is the output of the test runner showing all passing unit tests:

![Unit Tests Output](assets/Tests.png)

To execute the unit tests, open a terminal in the root directory and run:
```bash
dotnet test FizzBuzzAssessment.Tests/FizzBuzzAssessment.Tests.csproj
```

## Projects

| Project                    | Purpose                                                 |
| -------------------------- | ------------------------------------------------------- |
| `FizzBuzzAssessment`       | The application. Core logic is in `FizzBuzzDetector.cs` |
| `FizzBuzzAssessment.Tests` | xUnit unit tests (9 tests)                              | 

## Files

- `FizzBuzzDetector.cs` — the algorithm (`GetOverlappings`).
- `OverlappingResult.cs` — the result object (`Output` string + `Count`).
- `Program.cs` — a small demo that runs the detector.
- `FizzBuzzAssessment.Tests/FizzBuzzDetectorTests.cs` — the tests.

## How the rules work

1. The input is split into whitespace-separated pieces.
2. A piece counts as a word only if it contains alphanumeric characters. Pure symbols (like `,`) are ignored in the word count.
3. Word position determines the replacement:
   - Divisible by 15 → `FizzBuzz`
   - Divisible by 3 → `Fizz`
   - Divisible by 5 → `Buzz`
4. If a word is replaced, any attached punctuation is swallowed (e.g. `three,` → `Fizz`). Unchanged words keep theirs.
5. `Count` increases by 1 for each `Fizz`, `Buzz`, or `FizzBuzz`.