using System;
using System.Collections.Generic;

namespace Unity.BossRoom.Gameplay.GameplayObjects.RemoteConfig
{

    [Serializable]
    public class Projectile
    {
        public int Damage;
    }

    [Serializable]
    public class Skill
    {
        public int Amount;
        public int Range;
        public List<Projectile> Projectiles;
    }

    [Serializable]
    public class CharacterItem
    {
        public int BaseHP;
        public string Type;
        public Skill Skill1;
        public Skill Skill2;
        public Skill Skill3;
    }

    [Serializable]
    public class CharacterConfig
    {
        public List<CharacterItem> Data;
    }
}
