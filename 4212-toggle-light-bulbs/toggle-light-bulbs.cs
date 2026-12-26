public class Solution {
    public IList<int> ToggleLightBulbs(IList<int> bulbs) {
         bool[] isOn = new bool[101];
         foreach (int bulb in bulbs)
        {
            isOn[bulb] = !isOn[bulb];
        }

        List<int> result = new List<int>();
        for (int i = 1; i <= 100; i++)
        {
            if (isOn[i])
            {
                result.Add(i);
            }
        }
        return result;
    }
}