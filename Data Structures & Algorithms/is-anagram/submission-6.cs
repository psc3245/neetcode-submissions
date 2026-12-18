public class Solution {
    public bool IsAnagram(string s, string t) {
        int[] letters = new int[26];
        foreach (var c in s) {
            int val = (int)(char.ToLower(c)) - (int)('a');
            letters[val] ++;
        }
        foreach (var c in t) {
            int val = (int)(char.ToLower(c)) - (int)('a');
            letters[val] --;
        }

        return !letters.Any(l => l != 0);
    }
}
