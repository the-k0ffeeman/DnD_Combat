namespace DnD_Combat.Core
{
    public static class Dice
    {
        /// <summary>
        /// Rolls a dice with the specified number of sides.
        /// </summary>
        /// <param name="sides">The number of sides on the dice.</param>
        /// <returns>A random integer from 1 through sides, inclusive.</returns>
        public static int Roll(int sides)
        {
            return Random.Shared.Next(1, sides + 1);
        }
    }
}
