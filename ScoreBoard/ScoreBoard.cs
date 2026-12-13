using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScoreBoard
{
    internal class ScoreBoard
    {
        public string TeamName { get; set; }
        public int Points { get; set; }

        public ScoreBoard(string teamName, int points)
        {
            TeamName = teamName;
            Points = points;
        }

        public void AddPoints(int points)
        {
            if (points <= 0)
            {
                return;
            }

            Points += points;
        }

        public static void PrintScore(ScoreBoard board)
        {
            Console.WriteLine(board.TeamName + ": " + board.Points + " точки");
        }
    }
}
