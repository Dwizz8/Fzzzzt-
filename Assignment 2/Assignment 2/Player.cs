using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_2
{
    public class Player
    {
        //All the robot cards in the players hand
        private List<Card> _cardsInHand;

        //All the production unit cards in the players hand that are set aside to be built with during production rounds
        private List<Card> _productionUnitCardsInHand;

        //The players discard pile
        private List<Card> _discardPile;

        //Wether or not they get priority in an auction
        private bool _HasChiefMechanicSpanner = false;

        //The currently selected card by the player
        public RobotCard currentlySelected { get; set; }

        //The currently selected production unit by the player
        public ProductionUnitCard currentlySelectedProduction { get; set; }

        public bool _ResourcePicking { get; private set; } = false;

        public Player()
        {
            //declares the lists when the player is constructed
            _cardsInHand = new List<Card>();
            _productionUnitCardsInHand = new List<Card>();
            _discardPile = new List<Card>();
        }

        /// <summary>
        /// Adds a number of cards to the players hand
        /// </summary>
        /// <param name="Deck">Passes the deck of cards</param>
        /// <param name="number">How many cards do you want to draw?</param>
        public void DrawCard(List<Card> Deck, int number)
        {
            // Keep drawing until we've drawn 'number' cards or the deck runs out
            for (int i = 0; i < number && Deck.Count > 0; i++)
            {
                Card drawnCard = Deck[0];
                Deck.RemoveAt(0);

                if (drawnCard is ProductionUnitCard productionCard)
                    _productionUnitCardsInHand.Add(productionCard);
                else
                    _cardsInHand.Add(drawnCard);
            }
        }

        /// <summary>
        /// Essentially just makes the opponent choose the first card in its hand
        /// </summary>
        /// <param name="cardsInPlay"></param>
        public void AIChooseCard(List<RobotCard> cardsInPlay)
        {
            // Simple AI logic: play the first card in hand if its their turn
            if (_cardsInHand.Count > 0)
            {
                RobotCard cardToPlay = (RobotCard)_cardsInHand[0];
                cardToPlay.Revealed = true; // Reveal the card when played

                //Makes sure to add the cards to the cards in play and remove it from the players hand.
                _cardsInHand.RemoveAt(0);
                cardsInPlay.Add(cardToPlay);
            }
        }

        /// <summary>
        /// Adds a robot card to a production card and chooses the material they want to use for the production card out of the materials available in the robot card.
        /// </summary>
        /// <param name="resourceButtons">Dictionary mapping strings to radio buttons so as to render them visible when the player needs to choose a specific resource</param>
        public void Produce(Dictionary<string, RadioButton> resourceButtons)
        {
            //Checks to see if the method is being called to add a resource, or to choose a specific resource out of the available resources
            if (!_ResourcePicking)
            {
                //Creates a var list which stores only the resources that overlap.
                var matchingResources = currentlySelected.ResourceType
                    .Intersect(currentlySelectedProduction.ResourceType)
                    .ToList();

                //No valid resources at all, aka no match
                if (matchingResources.Count == 0)
                {
                    MessageBox.Show("This Robot Card cannot be used for this Production Unit.");
                    return;
                }

                //Exactly one valid resource, then it will immediately use that specifc resource on the production unit
                if (matchingResources.Count == 1)
                {
                    string resource = matchingResources[0];
                    currentlySelectedProduction.AddRobot(currentlySelected, resource);

                    //dont forget to remove the currently selected card from your hand.
                    CardsInHand.Remove(currentlySelected);
                    MessageBox.Show($"Added {resource} to the Production Unit!");
                    return;
                }

                //Show only matching resource buttons
                foreach (string resource in matchingResources)
                {
                    if (resourceButtons.TryGetValue(resource, out var rb))
                        rb.Visible = true;
                }

                // Otherwise if there is more than one valid resource, it will ask the user what resource they would like to use
                MessageBox.Show("Which material would you like to use for this production unit?");

                //Tells the game that we are in resource picking mode, which disallows the clicking of other buttons, as well as displaying
                //the confirm resource button
                _ResourcePicking = true;
            }
            else
            {
                //Wait for user to pick
                var selectedResource = resourceButtons
                    .FirstOrDefault(kv => kv.Value.Checked).Key;

                if (string.IsNullOrEmpty(selectedResource))
                {
                    MessageBox.Show("Please select a resource before continuing!");
                    return;
                }

                //Add the chosen resource
                currentlySelectedProduction.AddRobot(currentlySelected, selectedResource);
                MessageBox.Show($"Added {selectedResource} to the Production Unit!");

                //dont forget to remove the currently selected card from your hand.
                CardsInHand.Remove(currentlySelected);

                //Reset radio buttons
                foreach (var rb in resourceButtons.Values)
                {
                    rb.Checked = false;
                    rb.Visible = false;
                }

                _ResourcePicking = false;
            }
        }

        //This method is how the AI chooses what cards it wants to add to its production units, always keeping minimum 4 cards for the next round (Unless it has less than that 
        //to begin with)
        public void AIProductionStart()
        {
            // Make a copy of the hand so we can safely modify the original
            var robotsToProcess = _cardsInHand.ToList();

            foreach (RobotCard robot in robotsToProcess)
            {
                //First off checks if the robot can risk sacrificing this many cards (aka it keeps up to 6 cards)
                if (_cardsInHand.Count < 7)
                    return;

                bool used = false; // Track if the robot was used

                foreach (ProductionUnitCard product in _productionUnitCardsInHand)
                {
                    // Find a matching resource between the robot and the production unit
                    var matchingResource = robot.ResourceType
                        .FirstOrDefault(r => product.ResourceType.Contains(r));

                    // If a match is found, add the robot and stop checking further units, also checks that the product has completed production
                    if (matchingResource != null && product.CompletedProduction == false)
                    {
                        robot.Revealed = true;
                        product.AddRobot(robot, matchingResource);
                        used = true;
                        break; // Stop after assigning robot to one production unit
                    }
                }

                // Remove the robot from hand if it was used
                if (used)
                    _cardsInHand.Remove(robot);
            }
        }

        //Read and write property so that the player or AI can gain cards in their hand
        public List<Card> CardsInHand
        {
            get { return _cardsInHand; }
            set { _cardsInHand = value; }
        }

        //Read and write property so that the player or AI can gain production cards in their hand
        public List<Card> ProductionUnitCardsInHand
        {
            get { return _productionUnitCardsInHand; }
            set { _productionUnitCardsInHand = value; }
        }

        //Get and set for Discard Pile
        public List<Card> DiscardPile
        {
            get { return _discardPile; }
            set { _discardPile = value; }
        }

        //Read and write property of wether its their turn or not
        public bool IsTurn
        {
            get { return _HasChiefMechanicSpanner; }
            set { _HasChiefMechanicSpanner = value; }
        }
    }
}
