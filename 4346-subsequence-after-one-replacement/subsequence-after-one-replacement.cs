public class Solution {
    public bool CanMakeSubsequence(string s, string t) {
        int n = s.Length;
        int m = t.Length;

        if(n>m) return false;

        int noReplace =0;
        int oneReplace =0;

        foreach(char ch in t){
            if(oneReplace <n && s[oneReplace]==ch){
                oneReplace++;
            }

            oneReplace=Math.Max(oneReplace,noReplace+1);

            if(oneReplace==n){
                return true;
            }

            if(noReplace <n && s[noReplace]==ch){
                noReplace++;
            }
        }
        return false;
    }
}