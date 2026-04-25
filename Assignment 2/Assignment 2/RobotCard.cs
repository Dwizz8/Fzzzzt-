using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace Assignment_2
{
    //Inherits from the superclass Card
    public class RobotCard : Card
    {
        private int _power;

        /// <summary>
        /// Constructs a robot card
        /// </summary>
        /// <param name="resources">What resources this card has available to use</param>
        /// <param name="power">The auction power of this robot</param>
        /// <param name="points">The amount of points this robot scores at the end of the game</param>
        /// <param name="conveyorbeltnumber">The amount of cards that are flipped back upside up when revealed</param>
        public RobotCard(string[] resources, int power, int points, int conveyorbeltnumber) : base("Robot", resources, points, conveyorbeltnumber)
        {
            _power = power;
        }

        //Read only as can't change it
        public int Power
        {
            get { return _power; }
        }

        //Just for display in the listbox
        public string CardType
        {
            get { return "Robot"; }
        }

        //Checks if the card has been revealed, had to check again in this class as i needed to add the power value as well
        public override string ToString()
        {
            if (!HasBeenRevealed)
            {
                return base.ToString();
            }
            else
            {
                return $"{base.ToString()} | Power: {_power}";
            }
        }
    }
}
