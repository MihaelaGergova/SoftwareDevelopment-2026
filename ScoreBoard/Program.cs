using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScoreBoard
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ScoreBoard first = new ScoreBoard("отбор А", 0);
            ScoreBoard second = new ScoreBoard("отбор Б", 0);

            ScoreBoard.PrintScore(first);
            ScoreBoard.PrintScore(second);

            first.AddPoints(3);
            ScoreBoard.PrintScore(first);
            ScoreBoard.PrintScore(second);

            first.AddPoints(-1);
            first.AddPoints(0);
            ScoreBoard.PrintScore(first);
        }
    }
}
