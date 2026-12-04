public class Solution
{
    public string AddStrings(string num1, string num2)
    {
        int i = num1.Length - 1;
        int j = num2.Length - 1;
        int carry = 0;

        string result = "";

        while (i >= 0 || j >= 0 || carry > 0)
        {
            int a = i >= 0 ? num1[i] - '0' : 0;
            int b = j >= 0 ? num2[j] - '0' : 0;

            int sum = a + b + carry;

            result = (sum % 10) + result;
            carry = sum / 10;

            i--;
            j--;
        }

        return result;
    }
}