using System;
using System.IO;
using System.Collections.Generic;

namespace ThreeDMatrixCounter
{
    class Program
    {
        static void Main(string[] args)
        {
            int n = 30;
            int trials = 500000;

            var random = new Random();

            var results = new List<string>();
            results.Add($"Размерность матрицы: {n}");
            results.Add($"Количество испытаний: {trials}");
            results.Add("==================================");

            Dictionary<int, Dictionary<int, int>> ones_layers = new Dictionary<int, Dictionary<int, int>>();

            int[][] matrix = new int[n][];

            for (int tri = 0; tri < trials; tri++)
            {
                int ones_in_first_row = 0;
                int layers_count_for_dic = 0;
                // создание первого слоя
                for (int i = 0; i < n; i++)
                {
                    matrix[i] = new int[n];
                    for (int j = n - 1; j > i; j--)
                    {
                        if (i == 0)
                        {
                            int r = random.Next(2) == 1 ? 1 : 0; 
                            if (r == 1)
                            {
                                ones_in_first_row = j;
                                if (!ones_layers.ContainsKey(ones_in_first_row)) { ones_layers[ones_in_first_row] = new Dictionary<int, int>(); }
                                for (int k = j; k > 0; k--)
                                {
                                    matrix[i][k] = 1;
                                }
                                break;
                            }
                            else
                            {
                                ones_layers[0] = new Dictionary<int, int>();
                                matrix[i][j] = 0;
                            }
                        }
                        else
                        {
                            bool can_be_1 = matrix[i - 1][j] == 1;
                            if (!can_be_1)
                            {
                                matrix[i][j] = 0;
                            }
                            if (can_be_1)
                            {
                                int r = random.Next(2) == 1 ? 1 : 0;
                                if (r == 1)
                                {
                                    for (int k = j; k > i; k--)
                                    {
                                        matrix[i][k] = 1;
                                    }
                                    break;
                                }
                                else
                                {
                                    matrix[i][j] = 0;
                                }

                            }
                        }
                    }
                }

                //AddMatrixToList(matrix, results);
                //results.Add("\n");


                //создание следующих слоев
                for (int layer_count = 1; layer_count < n; layer_count++)
                {
                    bool not_all_zeroes = false;
                    int[][] matrix_temp = new int[n][];
                    for (int i = 0; i < n; i++)
                    {
                        matrix_temp[i] = new int[n];
                        Array.Copy(matrix[i], matrix_temp[i], n);
                    }
                    matrix_temp[layer_count] = new int[n];
                    for (int j = layer_count; j < n; j++)
                    {
                        for (int k = n - 1; k > j; k--)
                        {
                            bool canBeOne;
                            if (j == 1) { canBeOne = matrix[j][k] == 1; }
                            else { canBeOne = matrix_temp[j - 1][k] == 1 && matrix[j][k] == 1; }

                            if (canBeOne)
                            {
                                int r = random.Next(2) == 1 ? 1 : 0;
                                if (r == 1)
                                {
                                    for (int make_all_left_ones = k; make_all_left_ones > j; make_all_left_ones--)
                                    {
                                        matrix_temp[j][make_all_left_ones] = 1;
                                        not_all_zeroes = true;
                                    }
                                    break;
                                }
                                else
                                {
                                    matrix_temp[j][k] = 0;
                                }
                            }
                            else
                            {
                                matrix_temp[j][k] = 0;
                            }
                        }
                    }


                    if (!not_all_zeroes)
                    {
                        layers_count_for_dic = layer_count;
                        if (ones_layers[ones_in_first_row].ContainsKey(layers_count_for_dic))
                        {
                            ones_layers[ones_in_first_row][layers_count_for_dic]++;
                        }
                        else
                        {
                            ones_layers[ones_in_first_row][layers_count_for_dic] = 1;
                        }
                       //results.Add("all zeroes\n");
                        break;
                    }
                    for (int i = 0; i < n; i++)
                    {
                        matrix[i] = new int[n];
                        Array.Copy(matrix_temp[i], matrix[i], n);
                    }
                    //AddMatrixToList(matrix_temp, results);
                    //results.Add(" \n");
                }
            }
            int sum = 0;

            foreach (var outerPair in ones_layers.OrderBy(x => x.Key))
            {
                int sum_in_layer = 0;
                int onesCount = outerPair.Key;
                Dictionary<int, int> innerDict = outerPair.Value;

                results.Add($"Ones in first row: {onesCount}");

                foreach (var innerPair in innerDict.OrderBy(x => x.Key))
                {
                    int layerKey = innerPair.Key;
                    int value = innerPair.Value;
                    sum_in_layer += value;
                    results.Add($"  Layers {layerKey}: {value}\n");
                    sum  += value;
                }

                double M = 0;
                foreach (var innerPair in innerDict.OrderBy(x => x.Key))
                {
                    double layerKey = innerPair.Key;
                    double value = innerPair.Value;
                    double p_i = value / sum_in_layer;
                    M += layerKey * p_i;
                }
                results.Add($"Mathematical expectation: {M}\n");
                
                double D = 0;
                foreach (var innerPair in innerDict.OrderBy(x => x.Key))
                {
                    int layerKey = innerPair.Key;
                    int value = innerPair.Value;
                
                    double p_i = (double)value / sum_in_layer; // Вероятность
                    D += Math.Pow(layerKey - M, 2) * p_i;
                }
                results.Add($"Dispersion: {D}\n");
            }
            string filename = $"matrix_results.txt";
            results.Add($"\n sum: {sum}\n");
            results.Add("\n\n");

           File.AppendAllLines(filename, results);
        }

        public static void AddMatrixToList(int[][] matrix, List<string> results)
        {
            if (matrix == null || results == null)
                return;

            for (int i = 0; i < matrix.Length; i++)
            {
                if (matrix[i] != null)
                {
                    string row = string.Join("", matrix[i]);
                    results.Add(row);
                }
            }
        }
    }
}






            
                

            



