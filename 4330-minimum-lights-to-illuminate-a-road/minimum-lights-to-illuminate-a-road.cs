using System;

public class Solution {
    public int MinLights(int[] lights) {
        int n = lights.Length;
        int[] diff = new int[n + 1];
        for (int i = 0; i < n; i++) {
            if (lights[i] > 0) {
                int left = Math.Max(0, i - lights[i]);
                int right = Math.Min(n - 1, i + lights[i]);
                diff[left]++;
                diff[right + 1]--;
            }
        }
        int activeLights = 0;
        int addedBulbs = 0;
        int pos = 0;

        while (pos < n) {
            activeLights += diff[pos];

            if (activeLights > 0) {
                pos++;
            } else {
                addedBulbs++;
                if (pos + 1 < n) activeLights += diff[pos + 1];
                if (pos + 2 < n) activeLights += diff[pos + 2];
                pos += 3;
            }
        }

        return addedBulbs;
    }
}
