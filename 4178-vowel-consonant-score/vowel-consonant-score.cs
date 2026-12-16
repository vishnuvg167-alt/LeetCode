public class Solution {
    public int VowelConsonantScore(string s) {
        int vowels = 0;
        int count = 0;

        foreach (char ch in s) {
            if (char.IsLetter(ch)) {
                if (ch == 'a' || ch == 'e' || ch == 'i' || ch == 'o' || ch == 'u') {
                    vowels++;
                } else {
                    count++;
                }
            }
        }

        return count == 0 ? 0 : vowels / count;
    }
}