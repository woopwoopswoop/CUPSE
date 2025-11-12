using System;

namespace CUPSE.Core
{
    /// <summary>
    /// Deterministic random number generator for online play synchronization
    /// </summary>
    public class DeterministicRNG
    {
        private System.Random rng;
        private int seed;
        private int eventId;

        public int Seed => seed;
        public int EventId => eventId;

        public DeterministicRNG(int seed)
        {
            this.seed = seed;
            this.rng = new System.Random(seed);
            this.eventId = 0;
        }

        public int Next(int minValue, int maxValue)
        {
            eventId++;
            return rng.Next(minValue, maxValue);
        }

        public int Next(int maxValue)
        {
            return Next(0, maxValue);
        }

        public int Next()
        {
            eventId++;
            return rng.Next();
        }

        public float NextFloat()
        {
            eventId++;
            return (float)rng.NextDouble();
        }

        public void SetState(int newSeed, int newEventId)
        {
            this.seed = newSeed;
            this.eventId = newEventId;
            this.rng = new System.Random(seed);

            // Advance to the correct event
            for (int i = 0; i < newEventId; i++)
            {
                rng.Next();
            }
        }

        public DeterministicRNG Clone()
        {
            var clone = new DeterministicRNG(seed);
            clone.SetState(seed, eventId);
            return clone;
        }
    }
}
