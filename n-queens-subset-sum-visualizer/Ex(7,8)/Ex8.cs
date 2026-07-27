using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ex_7_8_
{
    class Ex8
    {
        private List<List<int>> allRes = new List<List<int>>();

        public List<List<int>> getResults()
        {
            return allRes;
        }
        public void Operation(List<int> array, int N)
        {
            var startList = new List<int>(); 
            isSubsetSum(array, array.Count, N, startList);
        }

        private void isSubsetSum(List<int> set, int n, int sum, List<int> results)
        {
            if (sum == 0)
            {
                allRes.Add(results);
                return;
            }

            if (n == 0) return;

            isSubsetSum(set, n - 1, sum, results);
            var temporaryResults = new List<int>(results);
            temporaryResults.Add(set[n - 1]);
            isSubsetSum(set, n - 1, sum - set[n - 1], temporaryResults);
        }

    }
}
