using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FizzBuzzAssessment
{
    public class FizzBuzzDetector
    {
        public OverlappingResult GetOverlappings(string input)
        {
            if (input == null)
                throw new ArgumentNullException(nameof(input), "Input can't be null");

            if (input.Length < 7 || input.Length > 100)
                throw new ArgumentException($"Length must be between {7} and {100} characters", nameof(input));

            StringBuilder outPut = new StringBuilder();
            int overlapCount = 0;
            int wordCounter = 0;
            StringBuilder currentWord = new StringBuilder();

            for (int i = 0; i <= input.Length; i++)
            {
                bool end = i == input.Length;
                char c = end ? ' ' : input[i];
                bool isWhitespace = c == ' ' || c == '\n' || c == '\r' || c == '\t';

                if (end || isWhitespace)
                {
                    if (currentWord.Length > 0)
                    {
                        if (ContainsAlphanumeric(currentWord))
                        {
                            wordCounter++;
                            if (wordCounter % 3 == 0 && wordCounter % 5 == 0)
                            {
                                overlapCount++;
                                outPut.Append("FizzBuzz");
                            }
                            else if (wordCounter % 3 == 0)
                            {
                                overlapCount++;
                                outPut.Append("Fizz");
                            }
                            else if (wordCounter % 5 == 0)
                            {
                                overlapCount++;
                                outPut.Append("Buzz");
                            }
                            else
                                outPut.Append(currentWord);
                        }
                        else
                        {
                            outPut.Append(currentWord);
                        }

                        currentWord = new StringBuilder();
                    }

                    if (!end) 
                        outPut.Append(c);
                }
                else 
                    currentWord.Append(c);
            }

            var result = new OverlappingResult()
            {
                Output = outPut.ToString(),
                Count = overlapCount
            };

            return result;
        }

        private bool ContainsAlphanumeric(StringBuilder word)
        {
            foreach (var c in word.ToString())
            {
                bool isDigit = c >= '0' && c <= '9';
                bool isLower = c >= 'a' && c <= 'z';
                bool isUpper = c >= 'A' && c <= 'Z';

                if (isDigit || isLower || isUpper)
                    return true;
            }

            return false;
        }
    }
}
