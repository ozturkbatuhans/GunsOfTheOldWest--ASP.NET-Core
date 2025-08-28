namespace GunsOfTheOldWest.Services
{
    public class GameService
    {
        public int Bullets { get; set; } = 12;
        public bool Fire(out bool hit)
        {
            if (Bullets <= 0)
            {
                hit = false;
                return false;
            }

            Bullets--;
            Random rand = new Random();
            int value = rand.Next(0, 11);
            hit = value <= 3;
            return true;
        }

        public void AddBullets(int amount)
        {
            Bullets += amount;
        }
    }
}