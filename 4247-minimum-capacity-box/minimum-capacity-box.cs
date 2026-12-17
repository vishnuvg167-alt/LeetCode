public class Solution {
    public int MinimumIndex(int[] capacity, int itemSize) {
        int bestIndex=-1;

        for(int i=0;i<capacity.Length;i++){
            if(capacity[i]>=itemSize){
                if(bestIndex==-1|| capacity[i]<capacity[bestIndex]){
                    bestIndex=i;
                }
            }
        }

        return bestIndex;
    }
}