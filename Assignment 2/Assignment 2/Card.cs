using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_2
{
    //Superclass
    public class Card
    {
        //Wether the card is a robot or a production unit
        protected string _cardtype;

        //An array of all the resource that this Card has or needs
        protected string[] _resourcetype;

        //The amount of points that this card is worth
        protected int _points;

        //The conveyor belt number that the card holds
        protected int _conveyorBeltNumber;


        //This is so as to display the card in the listboxes or not
        protected bool HasBeenRevealed = false;

        /// <summary>
        /// A card in the game
        /// </summary>
        /// <param name="Cardtype">Wether the card is a robot or a production unit</param>
        /// <param name="resourcetype">An array of all the resource that this Card has or needs</param>
        /// <param name="points">The amount of points that this card is worth</param>
        /// <param name="conveyorBeltNumber">The conveyor belt number that the card holds</param>
        public Card(string Cardtype, string[] resourcetype, int points, int conveyorBeltNumber)
        {
            _cardtype = Cardtype;
            _resourcetype = resourcetype;
            _points = points;
            _conveyorBeltNumber = conveyorBeltNumber;
        }


        //Read only resource type for the card once it has been declared
        public string[] ResourceType
        {
            get { return _resourcetype; }
        }

        //Read and write as cards will want to be revealed when they are in your hand
        public bool Revealed
        {
            get { return HasBeenRevealed; }
            set { HasBeenRevealed = value; }
        }

        //Read only value for points
        public int Points
        {
            get { return _points; }
        }

        //Read only can't be changed
        public int ConveyorBeltNumber
        {
            get { return _conveyorBeltNumber; }
        }

        //Checks to see if the card is revealed or not before displaying it as a string inside the listbox
        public override string ToString()
        {
            if (!HasBeenRevealed)
            {
                return "Card is face down";
            }
            else
            {
                string resources = string.Join(", ", _resourcetype).PadRight(20);
                return $"{_cardtype.PadRight(10)} | {resources} | Points: {_points.ToString().PadRight(2)} | Conveyor: {_conveyorBeltNumber}";
            }
        }
    }
}
