using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1
{
    public class Node
    {

        public string value;
        public Node left, right;

        public Node(string item)
        {
            value = item;
            left = right = null;
        }
    }
    class Tree
    {
        private List<List<int>> pathsIndexes = new List<List<int>>();

        public List<List<String>> getWritePaths(Node tree) 
        {
            var pathsLists = new List<List<string>>();
            var leftChild = tree.left.value;
            var rightChild = tree.right.value;
            var writeList = pathsIndexes.Where(
                x => x.Last() == getSymbolIndex(leftChild) 
                || x.Last() == getSymbolIndex(rightChild)).ToList();

            foreach (var singleList in writeList) 
            {
                pathsLists.Add(singleList.Select(x => getSymbolByIndex(x)).ToList());
            }
            return pathsLists;
        }
        public Node calculatePaths(List<List<int>> graph, String startSymbol)
        {
            return CreatePath(graph, new Node(startSymbol), startSymbol, new List<int>());
        }

        private Node CreatePath(List<List<int>> graph, Node tree, String startSymbol, List<int> lockedindexes) 
        {
            lockedindexes.Add(getSymbolIndex(startSymbol));
            var indexes = checkAvailableRoute(graph, getSymbolIndex(startSymbol), lockedindexes);
            if (indexes.Count == 2)
            {
                tree.left = addNode(tree.left, getSymbolByIndex(indexes[0]));
                tree.right = addNode(tree.right, getSymbolByIndex(indexes[1]));
                tree.left = CreatePath(graph, tree.left, getSymbolByIndex(indexes[0]), lockedindexes);
                tree.right = CreatePath(graph, tree.right, getSymbolByIndex(indexes[1]), lockedindexes);
            }
            else if (indexes.Count == 1)
            {
                tree.left = addNode(tree.left, getSymbolByIndex(indexes[0]));
                tree.left = CreatePath(graph, tree.right, getSymbolByIndex(indexes[0]), lockedindexes);
            }
            else if (indexes.Count == 0)
            {
                tree = addNode(tree, startSymbol);
                pathsIndexes.Add(new List<int>(lockedindexes));
            }

            lockedindexes.RemoveAt(lockedindexes.Count - 1);
            return tree;
        }

        private Node addNode(Node tree, String symbol) 
        {
            if (tree == null) 
                tree = new Node(symbol);
            return tree;
        } 

        private List<int> checkAvailableRoute(List<List<int>> array_list, int start, List<int> usedIdexes)
        {
            var indexes = new List<int>();
            for (int i = 0; i < array_list.Count; i++)
            {
                if (array_list[start][i] != 0 && usedIdexes.All(x => x != i)) 
                {
                    indexes.Add(i);
                }
            }
            return indexes;
        }

        private int getSymbolIndex(String symbol) 
        {
            switch (symbol) 
            {
                case "a":
                    return 0;
                case "b":
                    return 1;
                case "c":
                    return 2;
                case "d":
                    return 3;
                case "e":
                    return 4;
                default:
                    return 0;
            }
        }

        private string getSymbolByIndex(int symbol)
        {
            switch (symbol)
            {
                case 0:
                    return "a";
                case 1:
                    return "b";
                case 2:
                    return "c";
                case 3:
                    return "d";
                case 4:
                    return "e";
                default:
                    return "a";
            }
        }
    }
}
