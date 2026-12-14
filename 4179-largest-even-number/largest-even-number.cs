public class Solution {
    public string LargestEven(string s) {
        int lastTwoIndex=s.LastIndexOf('2');

        if(lastTwoIndex==-1){
            return "";
        }

        return s.Substring(0,lastTwoIndex+1);
    }
}