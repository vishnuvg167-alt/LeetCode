public class Solution {
    public bool IsIsomorphic(string s, string t) {
        if (s.Length != t.Length) return false;

        int[] indexS = new int[128];
        int[] indexT = new int[128];

        for (int i = 0; i < s.Length; i++) {
            if (indexS[s[i]] != indexT[t[i]]) {
                return false;
            }

            indexS[s[i]]=i+1;
            indexT[t[i]]=i+1;
        }
        return true;
    }
}