public class Solution {
    public string TrimTrailingVowels(string s) {
        int i =s.Length-1;
        while (i>=0 && IsVowel(s[i])){
            i--;
        }
        return s.Substring(0,i+1);
    }
    private bool IsVowel(char c){
        return c=='a' || c=='e' || c=='i' || c=='o' || c=='u';
    }
}