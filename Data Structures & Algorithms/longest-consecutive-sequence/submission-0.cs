public class Solution {
    public int LongestConsecutive(int[] nums) {
        HashSet<int> mySet = nums.ToHashSet();

        int longestSequence = 0;

        for (int i = 0; i < nums.Length; i++)
        {
            // Check for new sequences... and left neighbours
            if (mySet.Contains(nums[i] - 1) == false)
            {
                int currentNum = nums[i];
                int currentStreak = 1;
                // check for the next number
                while (mySet.Contains(currentNum + 1))
                {
                    currentNum++;
                    currentStreak++;
                }
                if (currentStreak > longestSequence)
                {
                    longestSequence = currentStreak;
                }
            }
        }

        return longestSequence;
    }
}
