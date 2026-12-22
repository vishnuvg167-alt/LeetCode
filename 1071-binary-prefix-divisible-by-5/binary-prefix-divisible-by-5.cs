public class Solution {
    public IList<bool> PrefixesDivBy5(int[] nums) {
        var result=new List<bool>(nums.Length);
        int rem=0;

        foreach(int bit in nums){
            rem=((rem<<1)+bit)%5;
            result.Add(rem==0);
        }
        return result;
    }
}