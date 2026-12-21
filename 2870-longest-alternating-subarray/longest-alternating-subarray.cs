public class Solution {
    public int AlternatingSubarray(int[] nums) {
        int max = -1;
        int current = 1;
        for (int i = 1; i < nums.Length; i++) {
            int expectedDiff = (current % 2 == 1) ? 1 : -1;
            int actualDiff = nums[i] - nums[i - 1];

            if (actualDiff == expectedDiff) {
                current++;
                max = Math.Max(max, current);
            }
             else if (actualDiff == 1) {
                current = 2;
                max = Math.Max(max, current);
            }
             else {
                current = 1;
            }
        }
        return max;
    }
}