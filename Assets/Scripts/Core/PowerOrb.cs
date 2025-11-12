namespace CUPSE.Core
{
    public class PowerOrb
    {
        public PowerType Power { get; private set; }
        public bool IsIdentityKnown { get; set; } // For Orb Spy
        public int KnownByPlayer { get; set; } // -1 = unknown, 0 = player1, 1 = player2

        public PowerOrb(PowerType power)
        {
            Power = power;
            IsIdentityKnown = false;
            KnownByPlayer = -1;
        }
    }
}
