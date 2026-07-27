using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1
{
    public class ColorNode   
    {
        public string value;
        public string color;
        public ColorNode left, right;

        public ColorNode(string item, string itemColor)
        {
            value = item;
            color = itemColor;
            left = right = null;
        }
    }
    class ColorTree
    {

        public List<string> colors = new List<string>
            {
                "red",
                "blue",
                "green"
            };
        public ColorNode getColorTree(List<List<int>> graph) 
        {
            var aColorNode = new ColorNode("a", colors.First());
            return CreatePath(graph, aColorNode, "a", new List<ColorNode>());
        }

        private ColorNode CreatePath(List<List<int>> graph, ColorNode tree, String startSymbol, List<ColorNode> lockedindexes)
        {
            lockedindexes.Add(tree);
            var indexes = checkAvailableRoute(graph, getSymbolIndex(startSymbol), lockedindexes);
            if (indexes.Count == 3) 
            {
                indexes.RemoveAt(2);
            }
            if (indexes.Count == 2)
            {
                tree.left = addNode(tree.left, getSymbolByIndex(indexes[0]), getAvailableColor(graph, lockedindexes, indexes[0]));
                tree.right = addNode(tree.right, getSymbolByIndex(indexes[1]), getAvailableColor(graph, lockedindexes, indexes[1]));
                tree.left = CreatePath(graph, tree.left, getSymbolByIndex(indexes[0]), lockedindexes);
                tree.right = CreatePath(graph, tree.right, getSymbolByIndex(indexes[1]), lockedindexes);
            }
            else if (indexes.Count == 1)
            {
                tree.left = addNode(tree.left, getSymbolByIndex(indexes[0]), getAvailableColor(graph, lockedindexes, indexes[0]));
                tree.left = CreatePath(graph, tree.left, getSymbolByIndex(indexes[0]), lockedindexes);
            }
            else if (indexes.Count == 0)
            {
                tree = addNode(tree, startSymbol, getAvailableColor(graph, lockedindexes, getSymbolIndex(startSymbol)));
               // pathsIndexes.Add(new List<int>(lockedindexes));
            }

            lockedindexes.RemoveAt(lockedindexes.Count - 1);
            return tree;
        }

        private String getAvailableColor(List<List<int>> graph, List<ColorNode> usedColorsNode, int index)
        {
            var avilableColors = new List<string>(colors);
            usedColorsNode.ForEach(x => avilableColors.Remove(x.color));

            if (avilableColors.Count != 0)
            {
                return avilableColors.First();
            }
            else 
            {
                usedColorsNode.ForEach(x => 
                {
                    if (graph[getSymbolIndex(x.value)][index] == 0 && usedColorsNode.Last().color != x.color) 
                    {
                        avilableColors.Add(x.color);
                    }
                });
            }

            return avilableColors.Count == 0 ? "" : avilableColors.First();
        }

        private ColorNode addNode(ColorNode tree, String symbol, String color)
        {
            if (tree == null)
                tree = new ColorNode(symbol, color);
            return tree;
        }

        private List<int> checkAvailableRoute(List<List<int>> array_list, int start, List<ColorNode> usedIdexes)
        {
            var indexes = new List<int>();
            for (int i = 0; i < array_list.Count; i++)
            {
                if (array_list[start][i] != 0 && usedIdexes.All(x => getSymbolIndex(x.value) != i))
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
