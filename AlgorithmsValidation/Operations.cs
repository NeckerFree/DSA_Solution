using System.ComponentModel;
using System.Text;

namespace AlgorithmsValidation
{
    public static class Operations
    {
        public static string Multiply(string accum, int next)
        {
            StringBuilder result = new StringBuilder();
            char[] accumDigits = accum.ToCharArray();
            int residue = 0;
            for (int j = accumDigits.Length - 1; j >= 0; j--)
            {
                int partialMultiply = (int)(char.GetNumericValue(accumDigits[j])) * next;
                int totalMultiply = (residue + partialMultiply);
                int ones = totalMultiply % 10;
                result.Insert(0, ones);
                residue = (totalMultiply) / 10;
            }
            if (residue > 0)
            {
                result.Insert(0, residue);
            }
            return result.ToString();
        }

        public static string ExtraLongFactorials(int n)
        {
            string result = n.ToString();
            for (int i = n - 1; i >= 1; i--)
            {
                result = Multiply(result, i);
            }
            return result;
        }

        public static string AppendAndDelete1(string s, string t, int k)
        {
            int commonLength = 0;


            int minLength = Math.Min(s.Length, t.Length);
            for (int i = 0; i < minLength; i++)
            {
                if (s[i] != t[i])
                    break;
                commonLength++;
            }

            int totalOperations = (s.Length - commonLength) + (t.Length - commonLength);


            if (totalOperations == k)
            {
                return "Yes";
            }


            if (totalOperations < k)
            {
                if ((k - totalOperations) % 2 == 0 || k >= s.Length + t.Length)
                {
                    return "Yes";
                }
            }

            return "No";
        }

        public static string AppendAndDelete(string s, string t, int k)
        {
            int lengthS = s.Length;
            int lengthT = t.Length;
            // length difference greather than 0
            if (lengthS - lengthT > k)
            {
                return "No";
            }
            int minLength = Math.Min(lengthS, lengthT);
            int samePrefixChars = 0;
            // calculate how many chars are equals from the left
            for (int i = 0; i < minLength; i++)
            {
                if (s[i] != t[i]) break;
                samePrefixChars++;
            }
            if (samePrefixChars > 0)
            {
                //s and t have same prefix

                string sufixT = t.Substring(samePrefixChars); //Ok
                int countCharsToRemove = k - ((sufixT.Length > 0) ? sufixT.Length : samePrefixChars);
                int additionals = s.Length - samePrefixChars;
                if (additionals >= countCharsToRemove || samePrefixChars == s.Length)
                {
                    string prefixS = RemoveChars(s, countCharsToRemove); //Ok

                    string finalResult = AddChars(prefixS, t, k - countCharsToRemove);
                    if (finalResult.Equals(t))
                    {
                        return "Yes";
                    }
                }
            }
            else
            {
                if (k - lengthT >= lengthS)
                {
                    return "Yes";
                }
            }

            return "No";

        }

        private static string AddChars(string prefixS, string source, int countChars)
        {
            string removed = source.Substring(source.Length - countChars);
            prefixS = $"{prefixS}{removed}";
            return prefixS;
        }

        private static string RemoveChars(string s, int countChars)
        {
            while (countChars > 0)
            {
                s = string.IsNullOrEmpty(s) ? s : s.Remove(s.Length - 1);
                countChars--;
            }
            return s;
        }

        public static int queensAttack(int n, int k, int r_q, int c_q, List<List<int>> obstacles)
        {
            int minColRow = int.MaxValue;
            int maxColRow = int.MinValue;
            int minRowCol = int.MaxValue;
            int maxRowCol = int.MinValue;
            (int, int) downLeftMaxPosition = (int.MaxValue, int.MaxValue);
            (int, int) upRightMinPosition = (int.MaxValue, int.MaxValue);
            (int, int) upLeftPosition = (int.MaxValue, int.MinValue);
            (int, int) downRightPosition = (int.MaxValue, int.MaxValue);
            int queenDiff = r_q - c_q;
            foreach (var obstacle in obstacles)
            {
                int obstacleRow = obstacle[0];
                int obstacleColumn = obstacle[1];
                Console.WriteLine($"Obstáculo en fila {obstacleRow}, columna {obstacleColumn}");

                if (obstacleRow == r_q)
                {
                    if (obstacleColumn < c_q) minColRow = Math.Min(minColRow, obstacleColumn);
                    if (obstacleColumn > c_q) maxColRow = Math.Max(maxColRow, obstacleColumn);
                }
                if (obstacleColumn == c_q)
                {
                    if (obstacleRow < r_q) minRowCol = Math.Min(minRowCol, obstacleRow);
                    if (obstacleRow > r_q) maxRowCol = Math.Max(maxRowCol, obstacleRow);
                }
                if (obstacleRow - obstacleColumn == queenDiff)
                {
                    if (obstacleRow < r_q) downLeftMaxPosition = (Math.Min(downLeftMaxPosition.Item1, obstacleRow), Math.Min(downLeftMaxPosition.Item2, obstacleColumn));
                    if (obstacleRow > r_q) upRightMinPosition = (Math.Min(upRightMinPosition.Item1, obstacleRow), Math.Min(upRightMinPosition.Item2, obstacleColumn));
                }
                if (obstacleRow + obstacleColumn == r_q + c_q)
                {
                    if (obstacleColumn < c_q) upLeftPosition = (Math.Min(upLeftPosition.Item1, obstacleRow), Math.Max(upLeftPosition.Item2, obstacleColumn));
                    if (obstacleColumn > c_q) downRightPosition = (Math.Min(downRightPosition.Item1, obstacleRow), Math.Min(downRightPosition.Item2, obstacleColumn));
                }
            }

            int leftAllowed = (minColRow != int.MaxValue) ? c_q - minColRow - 1 : c_q - 1;
            int rightAllowed = (maxColRow != int.MinValue) ? maxColRow - c_q - 1 : n - c_q;
            int upAllowed = (maxRowCol != int.MinValue) ? maxRowCol - r_q - 1 : n - r_q;
            int downAllowed = (minRowCol != int.MaxValue) ? r_q - minRowCol - 1 : r_q - 1;
            int downLeftAllowed = (downLeftMaxPosition.Item1 != int.MaxValue) ? c_q - downLeftMaxPosition.Item1 - 1 : Math.Min(c_q, r_q) - 1;
            int upRightAllowed = (upRightMinPosition.Item1 != int.MaxValue) ? upRightMinPosition.Item1 - c_q - 1 : n - Math.Max(c_q, r_q);

            int upLeftAllowed;

            if ((upLeftPosition.Item1 != int.MaxValue))
            {
                upLeftAllowed = upLeftPosition.Item1 - c_q - 1;
            }
            else
            {
                if (r_q == n)
                {
                    upLeftAllowed = 0;
                }
                else if (r_q < n)
                {
                    upLeftAllowed = Math.Min(n, r_q + c_q - 1) - r_q;
                }
                else
                {
                    upLeftAllowed = (c_q - 1);
                }
            }


            int downRightAllowed;
            if ((downRightPosition.Item2 != int.MaxValue))
            {
                downRightAllowed = downRightPosition.Item2 - r_q - 1;
            }
            else
            {
                if ((c_q == n))
                {
                    downRightAllowed = 0;
                }
                else if ((c_q <= n))
                {
                    downRightAllowed = Math.Min(n, r_q + c_q - 1) - c_q;
                }
                else
                {
                    downRightAllowed = (r_q - 1);
                }
            }

            return leftAllowed + rightAllowed + upAllowed + downAllowed + downLeftAllowed + upRightAllowed + upLeftAllowed + downRightAllowed;
        }
    }
}
