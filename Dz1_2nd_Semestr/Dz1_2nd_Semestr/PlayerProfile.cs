using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Dz1_2nd_Semestr
{
    internal class PlayerProfile
    {
        private string playerName;
        private int maxLevel = 1;
        private int score = 0;

        public PlayerProfile(string playerName, int maxLevel, int score)
        {
            this.playerName = playerName;
            this.maxLevel = maxLevel;
            this.score = score;
        }

        public string PlayerName
        {
            get
            {
                return playerName;
            }
        }

        public int MaxLevel
        {
            get
            {
                return maxLevel;
            }
            set
            {
                maxLevel = value;
            }
        }

        public int Score
        {
            get
            {
                return score;
            }
            set
            {
                score = value;
            }
        }
    }
}
