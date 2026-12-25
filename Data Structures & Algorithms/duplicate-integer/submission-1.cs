public class Solution {
    public bool hasDuplicate(int[] nums) {
        HashSet<int> hashSet = new HashSet<int>();
        for (int i = 0; i < nums.Length; i++)
        {
            var isPresent = hashSet.Add(nums[i]);
            if(!isPresent)
            {
                return true;
            }
        }
        return false;
    }
}