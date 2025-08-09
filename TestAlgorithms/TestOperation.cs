using AlgorithmsValidation;
using Microsoft.VisualStudio.TestPlatform.Utilities;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestAlgorithms
{
    public class TestOperation
    {

        [Theory]
        [InlineData("2", 1, "2")]
        [InlineData("3", 2, "6")]
        [InlineData("10", 9, "90")]
        [InlineData("456", 9, "4104")]
        public void GivenValueAsStringAndInteger_CalculateMultiply_ReturnsResultAsString(string multiply1, int multiply2, string expected)
        {
            string current = Operations.Multiply(multiply1, multiply2);
            Assert.Equal(expected, current);
        }

        [Theory]
        [InlineData(25, "15511210043330985984000000")]
        public void ExtraLongFactorials_GivenInteger_ReturnsFactorialResult(int number, string expected)
        {
            string actual = Operations.ExtraLongFactorials(number);
            Assert.Equal(expected, actual);
        }


        [Theory]
        [InlineData("hackerhappy", "hackerrank", 9, "Yes")]
        [InlineData("aba", "aba", 7, "Yes")]
        [InlineData("ashley", "ash", 2, "No")]
        [InlineData("abcd", "abcdert", 10, "No")]
        public void AppendAndDelete_GivenTwoStringsAndOperationsNumber_ReturnsCorrectResponse(string s, string t, int k, string expected)
        {
            string result = Operations.AppendAndDelete1(s, t, k);
            Assert.Equal(expected, result);
        }

        public static IEnumerable<object[]> TestData()
        {
            yield return new object[] { 1, 0, 1, 1, new List<List<int>>(),
            0 };
            yield return new object[] { 4, 0, 4, 4, new List<List<int>>(),
            9 };

            yield return new object[] { 5, 3,4, 3, new List<List<int>>()
            {
                new List<int> {5, 5},
                new List<int> {4, 2},
                new List<int> {2, 3}
            }
            ,10 };

            yield return new object[] { 7, 5, 3, 3, new List<List<int>>()
            {
                new List<int> {1, 1},
                new List<int> {1, 3},
                new List<int> {3, 2},
                new List<int> {3, 6},
                new List<int> {5, 3}
            }
            ,13 };
            yield return new object[] { 8, 8, 3, 4, new List<List<int>>()
            {
                new List<int> {1, 2},
                new List<int> {1, 4},
                new List<int> {2, 5},
                new List<int> {3, 1},
                new List<int> {3, 6},
                new List<int> {6, 1},
                new List<int> {6, 4},
                new List<int> {7, 8},
            }
            ,12 };

        }

        [Theory]
        [MemberData(nameof(TestData))]
        public void QueensAttack_GivenEntry_ReturnsCorrectPositions(int n, int k, int r_q, int c_q, List<List<int>> obstacles, int expected)
        {
            int result = Operations.queensAttack(n, k, r_q, c_q, obstacles);
            Assert.Equal(expected, result);
        }


    }
}
