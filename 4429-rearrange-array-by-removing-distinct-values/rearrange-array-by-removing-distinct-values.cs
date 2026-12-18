public class Solution {
    public int[] RearrangeArray(int[] nums) {
        var counts = new SortedDictionary<int, int>();
        foreach (int num in nums) {
            if (counts.ContainsKey(num)) {
                counts[num]++;
            } else {
                counts[num] = 1;
            }
        }
        int[] ans = new int[nums.Length];
        int index = 0;
        var keys = new List<int>(counts.Keys);
        while (index < nums.Length) {
            foreach (int key in keys) {
                if (counts[key] > 0) {
                    ans[index++] = key;
                    counts[key]--;
                }
            }
        }

        return ans;
    }
}