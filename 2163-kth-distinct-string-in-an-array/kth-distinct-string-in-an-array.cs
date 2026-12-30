using System.Collections.Generic;

public class Solution {
    public string KthDistinct(string[] arr, int k) {
        Dictionary<string, int> counts = new Dictionary<string, int>();

        foreach (string s in arr) {
            if (counts.ContainsKey(s)) {
                counts[s]++;
            } else {
                counts[s] = 1;
            }
        }
        foreach (string s in arr) {
            if (counts[s] == 1) {
                k--;
                if (k == 0) {
                    return s;
                }
            }
        }

        return "";
    }
}
