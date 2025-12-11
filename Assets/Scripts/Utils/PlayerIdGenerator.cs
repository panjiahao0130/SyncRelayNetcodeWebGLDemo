using System;

namespace Unity.BossRoom.Utils
{
    public class PlayerIdGenerator
    {
        private static PlayerIdGenerator _instance;

        public string PlayerId { get; private set; }

        public static PlayerIdGenerator Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new PlayerIdGenerator();
                }
                return _instance;
            }
        }

        private PlayerIdGenerator()
        {
            PlayerId = Guid.NewGuid().ToString();
        }
    }
}
