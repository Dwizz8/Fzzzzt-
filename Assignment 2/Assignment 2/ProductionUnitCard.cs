using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_2
{
    //Inherits from the superclass Card
    public class ProductionUnitCard : Card
    {
        //Indicates if this card has been fully constructed
        private bool _completedProduction = false;

        //indicates how many times the unit has been fully constructed
        private int _completedSets;

        //Composition relationship
        //The list of robot cards that are attached to this production unit card
        private List<RobotCard> _robotCards = new List<RobotCard>();
        
        //The list of resources chosen out of the robots in the list.
        private List<string> _resources = new List<string>();


        /// <summary>
        /// A production unit card.
        /// </summary>
        /// <param name="resourcetype">What resources this card needs to finish production</param>
        /// <param name="points">The amount of points this production unit scores at the end of the game</param>
        /// <param name="conveyorbeltnumber"></param>
        public ProductionUnitCard(string[] resourcetype, int points, int conveyorbeltnumber)
            : base("Production", resourcetype, points, conveyorbeltnumber)
        {

        }

        //Adds a robot to the robot list of the production unit
        //A bit more of a complicated method, this adds the selected robot to the list of robots in produciton, however, it also decides which material that it want's
        //to take from the robot to add to the the resources that the production unit needs so as to work.
        public void AddRobot(RobotCard robot, string resource)
        {
            //adds the robot to the robot list
            _robotCards.Add(robot);
            
            //Adds the specific resource that the user wants to use as their resource, this also ensures that the robot and the corresponding resource are in the same index position
            _resources.Add(resource);

            UpdateProductionCount();
        }

        //This counts how many times the production has been produced. So for example if there were (Nut, Nut, Bolt, Bolt) inside the resources list, and the requirements 
        //for this production unit is just (Nut, Bolt), the completed sets would become 2
        public void UpdateProductionCount()
        {
            int completeSets = _resources
                .Select(required => ResourceType.Count(r => r == required))
                .DefaultIfEmpty(0)
                .Min();

            _completedSets = completeSets;

            // If we have at least one full set, mark as a valid production unit
            _completedProduction = (completeSets >= 1);
        }

        //Just for display
        public string CardType
        {
            get { return "Production"; }
        }

        //So as to be able to add and remove cards from our list
        public List<RobotCard> RobotCards
        {
            get { return _robotCards; }
            set { _robotCards = value; }
        }

        //Read only property for completed sets
        public int CompletedSets
        {
            get { return _completedSets; }
        }

        //Wether the produciton unit has been completely built or not
        public bool CompletedProduction
        {
            get { return _completedProduction; }
        }

        //Makes a read only condition for resources so that I can access it to display in a listbox
        public List<string> Resources
        {
            get { return _resources; }
        }

        //Returns it as a string
        public override string ToString()
        {
            return base.ToString();
        }
    }
}
