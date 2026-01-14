public static class Arrays
{
    /// <summary>
    /// This function will produce an array of size 'length' starting with 'number' followed by multiples of 'number'.  For 
    /// example, MultiplesOf(7, 5) will result in: {7, 14, 21, 28, 35}.  Assume that length is a positive
    /// integer greater than 0.
    /// </summary>
    /// <returns>array of doubles that are the multiples of the supplied number</returns>
    public static double[] MultiplesOf(double number, int length)
    {
        // 1) Define the function with two parameters: `start` (starting number) and `count` (how many multiples).
        // 2) Validate inputs: if `count <= 0`, return an empty array—no multiples to generate.
        // 3) Allocate a result array of doubles with length equal to `count`.
        // 4) Use a for-loop from i = 1 to i = count:
        //      - Compute the i-th multiple as start * i.
        //      - Store it at index (i - 1) in the result array.
        // 5) Return the result array.
        // Notes:

        // Step 2: Validate inputs
        if (length <= 0)
        {
            // No multiples requested—return an empty array
            return new double[0];
        }

        // Step 3: Allocate result storage
        double[] result = new double[length];

        // Step 4: Generate multiples
        for (int i = 1; i <= length; i++)
        {
            // The i-th multiple of `number` is number * i
            result[i - 1] = number * i;
        }

        // Step 5: Return the result
        return result;


    }

    /// <summary>
    /// Rotate the 'data' to the right by the 'amount'. For example:
    /// data = {1,2,3,4,5,6,7,8,9}, amount = 3 → {7,8,9,1,2,3,4,5,6}
    /// This function modifies the existing list in place.
    /// </summary>
    public static void RotateListRight(List<int> data, int amount)
    {
        // Step 1: Handle trivial cases
        int n = data.Count;
        if (n <= 1) return; // No rotation needed for empty or single-element lists

        // Step 2: Normalize amount (safe and avoids extra work)
        amount %= n;
        if (amount == 0) return; // Rotating by a multiple of n yields the same list

        // Step 3: Define a local helper to reverse a range in place
        void ReverseRange(int left, int right)
        {
            // Two-pointer swap until the range is reversed
            while (left < right)
            {
                int temp = data[left];
                data[left] = data[right];
                data[right] = temp;
                left++;
                right--;
            }
        }

        // Step 4: Apply the three-reverse technique
        // 4.1 Reverse the entire list
        ReverseRange(0, n - 1);

        // 4.2 Reverse the first 'amount' elements
        ReverseRange(0, amount - 1);

        // 4.3 Reverse the remaining 'n - amount' elements
        ReverseRange(amount, n - 1);
    }
    
    }