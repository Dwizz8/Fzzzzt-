using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Xml;

namespace Assignment_2
{
    public partial class Form1 : Form
    {
        private GameManagement Game;

        private Dictionary<string, RadioButton> resourceButtons;

        public Form1()
        {
            InitializeComponent();

            //Completely Initialises the game, setting everything up
            Game = new GameManagement();
            resourceButtons = new Dictionary<string, RadioButton>()
            {
                { "Nut", radioButtonNut },
                { "Bolt", radioButtonBolt },
                { "Oil", radioButtonOil },
                { "Cog", radioButtonCog }
            };

        }

        /// <summary>
        /// This is so that a player can start a new game if they want to restart
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void startGameToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Game.InitialiseGame();
            UpdateUI();
        }

        /// <summary>
        /// Updates the UI elements to reflect the current game state
        /// Essentially for each listbox and list, it will clear the items in the listbox and then add all the items that are in the corresponding list to the listbox, this 
        /// is so that when a list is changed, the listbox is changed with it.
        /// </summary>
        private void UpdateUI()
        {
            //The deck listbox showing all the cards in the deck (They are face down haha)
            listBoxDeck.Items.Clear();
            foreach (Card c in Game.deck)
                listBoxDeck.Items.Add(c);

            //Your cards
            PlayerCards.Items.Clear();
            foreach (Card c in Game.Player1.CardsInHand)
            {
                c.Revealed = true;
                PlayerCards.Items.Add(c);
                c.Revealed = false;
            }

            //The opponents cards
            EnemyCards.Items.Clear();
            foreach (Card c in Game.AI.CardsInHand)
            {
                c.Revealed = false;
                EnemyCards.Items.Add(c);
            }

            //The current faceoff cards
            CardsInPlay.Items.Clear();
            foreach (Card c in Game.cardsInPlay)
            {
                c.Revealed = true;
                CardsInPlay.Items.Add(c);
            }

            //All the auction cards
            AuctionCards.Items.Clear();
            foreach (Card c in Game.cardsInAuction)
                AuctionCards.Items.Add(c);

            //Passes the chief mechanic spanner (Whoevers turn it is) to the correct player depending on whos turn it is
            if (Game.Player1.IsTurn)
            {
                Player1ChiefMechanic.Visible = true;
                AIChiefMechanic.Visible = false;
            }
            else
            {
                Player1ChiefMechanic.Visible = false;
                AIChiefMechanic.Visible = true;
            }

            //This TOOK SO LONG TO FIND ISOtghui qwBVEitgb eskd.jb
            //For the production units of the player
            PlayerProduction.Items.Clear();
            //Goes through the production units in hand
            foreach (ProductionUnitCard c in Game.Player1.ProductionUnitCardsInHand)
            {
                c.Revealed = true;
                //Looks at a specific production unit cards, and adds that specifc robot units cards into the listbox with it
                //That way it shows and displays which Robots belong to which production unit cards easy as.
                PlayerProduction.Items.Add(c);
                foreach (RobotCard d in c.RobotCards)
                {
                    d.Revealed = true;
                    PlayerProduction.Items.Add(d);
                }
            }

            //Does the same thing with the enemies production units, (You can see their production unit cards, as well as the robots assigned to them)
            EnemyProduction.Items.Clear();
            foreach (ProductionUnitCard c in Game.AI.ProductionUnitCardsInHand)
            {
                c.Revealed = true;
                EnemyProduction.Items.Add(c);
                foreach (RobotCard d in c.RobotCards)
                {
                    d.Revealed = true;
                    EnemyProduction.Items.Add(d);
                }
            }


            //Displays which round of the game we are on, as well as displaying the correct buttons to the user so that they can add correct robot cards to the production units
            if (Game._Round)
            {
                Auction.Visible = true;
                Production.Visible = false;
                buttonEndProduction.Visible = false;
                buttonAddProduction.Visible = false;
            }
            else
            {
                Auction.Visible = false;
                Production.Visible = true;
                buttonEndProduction.Visible = true;
                buttonAddProduction.Visible = true;
            }

            if (Game.Player1._ResourcePicking)
            {
                buttonConfirmResource.Visible = true;
                buttonAddProduction.Visible = false;
            }
            else
            {
                buttonConfirmResource.Visible = false;
            }
        }

        /// <summary>
        /// Plays the currently selected card in the bid.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void buttonPlayCard_Click(object sender, EventArgs e)
        {
            // If the player has no cards, AI automatically wins this auction.
            if (Game.Player1.CardsInHand.Count == 0)
            {
                MessageBox.Show("You have no cards to play. The AI wins this auction!");
                Game.AuctionWinner(); // Directly call the winner logic instead of running a full auction round
                UpdateUI();
                return;
            }

            // Ensure a valid card is selected and belongs to the player’s hand
            if (Game.Player1.currentlySelected == null || !Game.Player1.CardsInHand.Contains(Game.Player1.currentlySelected))
            {
                MessageBox.Show("Please choose a Robot Card to play.");
                return;
            }

            // Make sure it's actually an auction round
            if (!Game._Round)
                return;

            // Run the auction round normally
            Game.AuctionRound();
            UpdateUI();
        }

        //Assigns the currently selected card in the players hand to the currently selected variable in my Game class
        private void PlayerCards_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (PlayerCards.SelectedItem != null)
            {
                Game.Player1.currentlySelected = (RobotCard)PlayerCards.SelectedItem;
            }
        }

        //Adds the currently selected robot card to the currently selected production unit
        private void buttonAddProduction_Click(object sender, EventArgs e)
        {
            //Checks if it is in a production round first
            if (Game._Round)
                return;


            //Checks the player has selected both an item inside the players hand and one of their production unit cards
            if (PlayerCards.SelectedItem == null || PlayerProduction.SelectedItem == null
                || !Game.Player1.CardsInHand.Contains(Game.Player1.currentlySelected))
            {
                MessageBox.Show("Please choose a Robot Card and a Production Card");
                return;
            }

            //Calls the Produce method
            Game.Player1.Produce(resourceButtons);

            //Updates the UI
            UpdateUI();
        }

        //Assigns the currently selected production unit card in the players hand to the currently selected production unit variable in my Game class
        private void PlayerProduction_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (PlayerProduction.SelectedItem != null)
            {
                if (PlayerProduction.SelectedItem is ProductionUnitCard s)
                    Game.Player1.currentlySelectedProduction = (ProductionUnitCard)PlayerProduction.SelectedItem;

                //Displays the Currently selected product and its resources equated to it.
                if (Game.Player1.currentlySelectedProduction != null)
                {
                    MaterialsProduction.Items.Clear();
                    MaterialsProduction.Items.Add(Game.Player1.currentlySelectedProduction);
                    foreach (string T in Game.Player1.currentlySelectedProduction.Resources)
                    {
                        MaterialsProduction.Items.Add(T);
                    }
                }
            }
        }

        //The player decides when they want to end the production round
        private void buttonEndProduction_Click(object sender, EventArgs e)
        {
            Game.EndProduction();
            UpdateUI();
        }

        /// <summary>
        /// This is so that the player can confirm what resource they want to use
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void buttonConfirmResource_Click(object sender, EventArgs e)
        {
            Game.Player1.Produce(resourceButtons);

            UpdateUI();
        }

        /// <summary>
        /// Constantly updates the listbox that shows what resources are being used for what
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void EnemyProduction_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (EnemyProduction.SelectedItem != null)
            {
                if (EnemyProduction.SelectedItem is ProductionUnitCard s)
                {
                    Game.AI.currentlySelectedProduction = (ProductionUnitCard)EnemyProduction.SelectedItem;
                }

                //Displays the Currently selected product of the enemy and its resources equated to it. (THis was for testing purposes but i left it in anyway.
                if (Game.AI.currentlySelectedProduction != null)
                {
                    MaterialsAIProduction.Items.Clear();
                    MaterialsAIProduction.Items.Add(Game.AI.currentlySelectedProduction);
                    foreach (string T in Game.AI.currentlySelectedProduction.Resources)
                    {
                        MaterialsAIProduction.Items.Add(T);
                    }
                }
            }
        }
    }
}
