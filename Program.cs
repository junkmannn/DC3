using System;
using System.Numerics;

namespace DC3 {
    internal class Program {
        static void Main(string[] args) {
            var str = "abcabcacab";
            var str2 = str.Select(c => c - 'a' + 1).Concat(new[] { 0, 0, 0 }).ToArray();

            /*
            var r12 = new[] {
                1, 4, 7, 10,
                2, 5, 8
            };

            var sorter = new RadixSorter(7);

            sorter.Sort(str2, r12, 4);
            */

            DC3(str2, 4);

            Console.WriteLine("Hello, World!");
        }

        private class RadixSorter {
            private int[] Counts { get; }
            private int[] Output { get; }

            public RadixSorter(int maxLength) {
                Counts = new int[16];
                Output = new int[maxLength];
            }

            public void SortSA12(int[] str, int[] sa12, int alphabetSize) {
                SortSA(str, sa12, 3, alphabetSize);
            }

            public void SortSA0(int[] str, int[] sa0, int alphabetSize) {
                SortSA(str, sa0, 1, alphabetSize);
            }

            private void SortSA(int[] str, int[] sa, int range, int alphabetSize) {
                var numPasses = (BitOperations.Log2((uint)alphabetSize) >> 2) + 1;

                for (var i = range - 1; i >= 0; --i) {
                    for (int p = 0, j = 0; p < numPasses; ++p, j += 4) {
                        Array.Clear(Counts);
                        Array.Clear(Output, 0, sa.Length);

                        for (var k = 0; k < sa.Length; ++k) {
                            ++Counts[(str[sa[k] + i] >> j) & 0xFF];
                        }

                        for (var k = 1; k < 16; ++k) {
                            Counts[k] += Counts[k - 1];
                        }

                        for (var k = sa.Length - 1; k >= 0; --k) {
                            var countIndex = (str[sa[k] + i] >> j) & 0xFF;
                            Output[Counts[countIndex] - 1] = sa[k];
                            --Counts[countIndex];
                        }

                        for (var k = 0; k < sa.Length; ++k) {
                            sa[k] = Output[k];
                        }
                    }
                }
            }
        }

        private static int[] DC3(int[] str, int alphabetSize) {
            var radixSorter = new RadixSorter((str.Length - 1) / 3 + (str.Length - 2) / 3);
            return DC3Impl(str, alphabetSize, radixSorter);
        }

        private static int[] DC3Impl(int[] str, int alphabetSize, RadixSorter radixSorter) {
            var length0 = str.Length / 3;
            var length1 = (str.Length - 1) / 3;
            var length2 = (str.Length - 2) / 3;
            var sa = new int[length0 + length1 + length2];
            var sa0 = new int[length0];
            var sa12 = new int[length1 + length2];
            var sa0i = 0;
            var sa12i = 0;
            var r = 1;
            var subStr = new int[sa12.Length + 3];

            for (int i = 0, j = 1; i < length1; ++i, j += 3) {
                sa12[i] = j;
            }

            for (int i = 0, j = 2; i < length2; ++i, j += 3) {
                sa12[length1 + i] = j;
            }

            radixSorter.SortSA12(str, sa12, alphabetSize);

            if (str.Length % 3 == 0) {
                sa0[sa0i++] = str.Length - 3;
            }

            if (sa12[0] % 3 == 1) {
                subStr[sa12[0] / 3] = r;
                sa0[sa0i++] = sa12[0] - 1;
            } else {
                subStr[sa12[0] / 3 + length1] = r;
            }

            for (var i = 1; i < sa12.Length; ++i) {
                var eq = str[sa12[i]] == str[sa12[i - 1]] &
                    str[sa12[i] + 1] == str[sa12[i - 1] + 1] &
                    str[sa12[i] + 2] == str[sa12[i - 1] + 2];

                if (!eq) {
                    ++r;
                }

                if (sa12[i] % 3 == 1) {
                    subStr[sa12[i] / 3] = r;
                    sa0[sa0i++] = sa12[i] - 1;
                } else {
                    subStr[sa12[i] / 3 + length1] = r;
                }
            }

            if (r < sa12.Length) {
                var subSA = DC3Impl(subStr, r + 1, radixSorter);
                sa0i = 0;

                if (str.Length % 3 == 0) {
                    sa0[sa0i++] = str.Length - 3;
                }

                for (var i = 1; i < subSA.Length; ++i) {
                    if (subSA[i] < length1) {
                        sa12[i - 1] = subSA[i] * 3 + 1;
                        sa0[sa0i++] = sa12[i - 1] - 1;
                    } else {
                        sa12[i - 1] = (subSA[i] - length1) * 3 + 2;
                    }

                    subStr[subSA[i]] = i;
                }
            }

            radixSorter.SortSA0(str, sa0, alphabetSize);

            sa0i = 0;
            sa12i = 0;

            while (sa0i < sa0.Length && sa12i < sa12.Length) {
                if (str[sa0[sa0i]] < str[sa12[sa12i]]) {
                    sa[sa0i + sa12i] = sa0[sa0i];
                    ++sa0i;
                } else if (str[sa0[sa0i]] > str[sa12[sa12i]]) {
                    sa[sa0i + sa12i] = sa12[sa12i];
                    ++sa12i;
                } else if (sa12[sa12i] % 3 == 1) {
                    if (subStr[(sa0[sa0i] + 1) / 3] < subStr[(sa12[sa12i] + 1) / 3 + length1]) {
                        sa[sa0i + sa12i] = sa0[sa0i];
                        ++sa0i;
                    } else {
                        sa[sa0i + sa12i] = sa12[sa12i];
                        ++sa12i;
                    }
                } else if (str[sa0[sa0i] + 1] < str[sa12[sa12i] + 1]) {
                    sa[sa0i + sa12i] = sa0[sa0i];
                    ++sa0i;
                } else if (str[sa0[sa0i] + 1] > str[sa12[sa12i] + 1]) {
                    sa[sa0i + sa12i] = sa12[sa12i];
                    ++sa12i;
                } else if (subStr[(sa0[sa0i] + 2) / 3 + length1] < subStr[(sa12[sa12i] + 2) / 3]) {
                    sa[sa0i + sa12i] = sa0[sa0i];
                    ++sa0i;
                } else {
                    sa[sa0i + sa12i] = sa12[sa12i];
                    ++sa12i;
                }
            }

            for (; sa0i < sa0.Length; ++sa0i) {
                sa[sa0i + sa12i] = sa0[sa0i];
            }

            for (; sa12i < sa12.Length; ++sa12i) {
                sa[sa0i + sa12i] = sa12[sa12i];
            }

            return sa;
        }
    }
}