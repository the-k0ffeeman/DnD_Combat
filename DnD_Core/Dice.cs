namespace DnD_Combat.Core
{
    public static class Dice
    {
        /// <summary>
        /// Rolls a die with the specified number of sides.
        /// </summary>
        /// <param name="sides">The number of sides on the die.</param>
        /// <returns>A random integer from 1 through sides, inclusive.</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Thrown when sides is less than or equal to zero.
        /// </exception>
        public static int Roll(int sides)
        {
            if (sides <= 0)
                throw new ArgumentOutOfRangeException(nameof(sides), "The number of sides must be positive.");

            return Random.Shared.Next(1, sides + 1);
        }
    }
}
