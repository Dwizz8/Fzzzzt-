using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;

namespace Assignment_2
{
    //This class will manage the overall game state, including player turns, card distribution, and scoring. This is as to not clutter the Form class with game logic.
    public class GameManagement
    {
        public Player Player1 { get; private set; }
        public Player AI { get; private set; }

        //Two Delegates for extra marks.
        // Delegate for awarding cards to a winner
        public delegate void AwardCardsDelegate(Card auctionedCard, RobotCard winningCard, RobotCard losingCard);

        // Delegate for showing result messages
        public delegate void ShowResultMessageDelegate(string message);

        //All the cards in the deck
        public List<Card> deck { get; private set; } = new List<Card>();
        
        // Cards currently in play on the table
        public List<RobotCard> cardsInPlay = new List<RobotCard>();

        //The cards being bid upon in the auction
        public List<Card> cardsInAuction = new List<Card>();

        /// <summary>
        /// The deck Building Variables
        /// </summary>
        private readonly Random rand = new Random();
        private readonly string[] resourceTypes = { "Nut", "Bolt", "Cog", "Oil" };

        //incrinemt counter for resource deciding
        private int resourceTypeCount = 0;

        //The round we are currently on, true is auction false is production.
        public bool _Round { get; private set; } = true;

        //The correct delegates
        private AwardCardsDelegate? _awardCards;
        private ShowResultMessageDelegate? _showResult;

        //Constructor
        public GameManagement()
        {
            Player1 = new Player { IsTurn = true };
            AI = new Player();
        }

        /// <summary>
        /// Completely starts the game, clearing the deck, the cards in hand, the ai cards in hand, etc.
        /// </summary>
        public void InitialiseGame()
        {
            deck.Clear();
            Player1.CardsInHand.Clear();
            AI.CardsInHand.Clear();
            cardsInAuction.Clear();
            cardsInPlay.Clear();

            //Builds the full deck of cards
            deck = BuildFullDeck();

            //Deal Starting Hands
            SetupStartingHands();
        }

        /// <summary>
        /// Public method to build the full deck
        /// </summary>
        /// <returns>The full deck of cards</returns>
        public List<Card> BuildFullDeck()
        {
            //Clears the deck first
            deck.Clear();

            AddRobotCards(10, 1, 1);  // 10 Power 1 Robots

            for (int i = 0; i < 6; i++)
            {
                AddProductionUnitCard(6);      // 6 Two-resource production units
                AddRobotCards(1, 2, 2);        // Power 2 robots, this could be outside the for loop written as (AddRobotCards(6, 2, 2) but it looks nicer this way
                AddRobotCards(1, 3, 2);        // Power 3 robots
            }

            for (int i = 0; i < 4; i++)
            {
                AddRobotCards(1, 4, 3);        // Power 4 robots
                AddRobotCards(1, 3, -1);       // Fzzzt cards
                AddRobotCards(1, 5, 3);        // Power 5 robots
            }

            for (int i = 0; i < 2; i++)
            {
                deck.Add(new RobotCard(resourceTypes, 0, 0, 5)); // Upgrade
                AddProductionUnitCard(9); // 3-resource production units
                IncrementResourceType();
            }

            AddProductionUnitCard(13); // 4-resource card
            AddProductionUnitCard(3);  // 1-resource card

            return Shuffle(deck);
        }

        /// <summary>
        /// Adds a number of robot cards with the given stats
        /// </summary>
        /// <param name="count">The amount of robot cards we want to make</param>
        /// <param name="power">The power of the specific robot cards we want to make</param>
        /// <param name="points">The amount of points that the speific robot is worth</param>
        private void AddRobotCards(int count, int power, int points)
        {
            for (int i = 0; i < count; i++)
            {
                RobotCardMaking(resourceTypeCount, power, points);
                IncrementResourceType();
            }
        }

        /// <summary>
        /// Helper method to create a robot card with the given stats
        /// </summary>
        /// <param name="resource">passes in the resource type count, I could just use the resourcetypecount variable, but this makes it a bit easier to keep track of</param>
        /// <param name="power">The power of the specific robot cards we want to make</param>
        /// <param name="points">The amount of points that the speific robot is worth</param>
        private void RobotCardMaking(int resource, int power, int points)
        {
            //Makes all the fzzzzt cards. (Checks if the points is -1, then just makes the card)
            if (points == -1)
            {
                deck.Add(new RobotCard(Array.Empty<string>(), power, points, rand.Next(1, 6)));
                return;
            }

            //This is so that the random resource integer is not the same as the resource integer, therefore ensuring that when we have a robot card with 2 resources, the 
            //second resource is not the exact same as the first one.
            int randResource;
            do { randResource = rand.Next(4); } while (randResource == resource);

            //Check that if a random variable hits 1, and the power of the card is greater than 1 (As cards with power 1 can't have more than one resource)
            bool twoResources = rand.Next(2) == 1 && power > 1;

            //if two resources is true, use the first array, otherwise use the second
            string[] selected = twoResources
                ? new[] { resourceTypes[resource], resourceTypes[randResource] }
                : new[] { resourceTypes[resource] };

            //Adds the card to the deck
            deck.Add(new RobotCard(selected, power, points, rand.Next(1, 6)));
        }

        /// <summary>
        /// Adds a production unit card with the given points value
        /// </summary>
        /// <param name="points">The points that the production unit is worth</param>
        private void AddProductionUnitCard(int points)
        {
            //Shuffles an array using the shuffle method
            int[] shuffled = Shuffle(new[] { 0, 1, 2, 3 });

            //This is switch statement, which assigns to the array what resource type to use depending on the amount of points the production unit card is worth.
            //This is not completely random and I'll probably change this later to be completely random, as all production units will share the need for one resource type
            //For example if (shuffled[0] = Nut) then all the production units will need a nut to be complete.

            //actually that was wrong, as every time this method is called there is a new array for shuffled and so the production unit cards are completely random.
            string[] selected = points switch
            {
                3 => new[] { resourceTypes[shuffled[0]] },
                6 => new[] { resourceTypes[shuffled[0]], resourceTypes[shuffled[1]] },
                9 => new[] { resourceTypes[shuffled[0]], resourceTypes[shuffled[1]], resourceTypes[shuffled[2]] },
                13 => resourceTypes,
                _ => Array.Empty<string>()
            };

            //Adds the production unit card to the deck.
            deck.Add(new ProductionUnitCard(selected, points, 3));
        }
        
        /// <summary>
        /// Generic shuffle for any array
        /// </summary>
        /// <typeparam name="T">Generic, is used for ints and Cards alike</typeparam>
        /// <param name="array"></param>
        /// <returns></returns>
        private T[] Shuffle<T>(T[] array)
        {
            //completely random shuffle
            for (int i = 0; i < array.Length; i++)
            {
                int r = i + rand.Next(array.Length - i);
                (array[i], array[r]) = (array[r], array[i]);
            }
            return array;
        }

        /// <summary>
        /// Shuffle and return a new list
        /// </summary>
        /// <param name="list">The list passed in</param>
        /// <returns>A shuffled deck of cards or whatever we are shuffling</returns>
        private List<Card> Shuffle(List<Card> list)
        {
            //Just calls the array shuffle but for lists.
            var array = Shuffle(list.ToArray());
            return array.ToList();
        }

        /// <summary>
        /// Moves on to the next resource type in a circular manner, this is specifically for the robot cards, as the production cards are completely random.
        /// </summary>
        private void IncrementResourceType() => resourceTypeCount = (resourceTypeCount + 1) % 4;

        /// <summary>
        /// Sets up the starting hands for both players
        /// </summary>
        private void SetupStartingHands()
        {
            //Creates two sets of starting hands for the player and the AI
            List<Card> startingHand = new List<Card>()
            {
                new RobotCard(new string[] { }, 0, 0, 0),
                new RobotCard(new[] { "Cog", "Bolt" }, 1, 1, 4),
                new RobotCard(new[] { "Oil" }, 2, 2, 4),
                new RobotCard(new[] { "Nut" }, 3, 2, 3)
            };

            List<Card> startingHand2 = new List<Card>()
            {
                new RobotCard(new string[] { }, 0, 0, 0),
                new RobotCard(new string[] { "Oil", "Bolt" }, 1, 1, 4),
                new RobotCard(new string[] { "Nut" }, 2, 2, 4),
                new RobotCard(new string[] { "Cog" }, 3, 2, 3)
            };

            //ensures the opponents cards are shuffled randomly so we dont know what we are facing against.
            startingHand2 = Shuffle(startingHand2);

            //Adds the starting hands to each players hand
            Player1.CardsInHand.AddRange(startingHand);
            AI.CardsInHand.AddRange(startingHand2);

            //Starts the auction round.
            AuctionStart();
        }

        /// <summary>
        /// Shuffles the cards in hand (which will be the mix of the discard pile and the cards in hand, and draws
        /// 6 cards from the mix, the remaining cards become the rest of the discard pile.
        /// </summary>
        private void DealCards()
        {
            //Creates a copy of the cards in hand for each player
            List<Card> _newList = Shuffle(Player1.CardsInHand);
            List<Card> _AInewList = Shuffle(AI.CardsInHand);

            //Clears the cards in hand
            Player1.CardsInHand.Clear();
            AI.CardsInHand.Clear();

            //Deals six cards out of the shuffled cards
            for (int i = 0; i < 6; i++)
            {
                Player1.DrawCard(_newList, 1);
                AI.DrawCard(_AInewList, 1);
            }

            //Makes the discard pile the remaining cards in the list
            Player1.DiscardPile = _newList;
            AI.DiscardPile = _AInewList;
        }

        /// <summary>
        /// Puts 8 cards face down on the table, and reveals the x amount of cards by the conveyor belt number on the first card
        /// </summary>
        private void AuctionStart()
        {
            //If there are no cards left in the deck,
            if (deck.Count == 0)
            {
                MessageBox.Show("This is the final production round, make your widgets wisely....");
                return;
            }
            //otherwise if the deck count is less than 8, deal the remaining cards out
            else if (deck.Count < 8)
            {
                for (int i = 0; i < deck.Count; i++)
                {
                    cardsInAuction.Add(deck[0]);
                    deck.RemoveAt(0);
                }
            }
            //Or just normally deal 8 cards out onto the table
            else
            {
                //Starts the auction round
                for (int i = 0; i < 8; i++)
                {
                    cardsInAuction.Add(deck[0]);
                    deck.RemoveAt(0);
                }
            }

            //Now it does the logic for revealing the specific cards.
            AuctionReveal();
        } ///Update for Points

        /// <summary>
        /// Logic for revealing the cards in auction
        /// </summary>
        private void AuctionReveal()
        {
            // Ensure there are cards to check, otherwise starts the production round.
            if (cardsInAuction.Count == 0)
            {
                Player1.CardsInHand = Player1.CardsInHand.Concat(Player1.DiscardPile).ToList();
                AI.CardsInHand = AI.CardsInHand.Concat(AI.DiscardPile).ToList();

                AI.AIProductionStart();
                _Round = false;

                //Or if there are no more cards anywhere, start the end of the game.
                if (deck.Count == 0)
                {
                    AuctionStart();
                }

                return;
            }
            
            // Only act if the top card isn’t already revealed, as we don't want to check every conveyor belt number.
            Card topCard = cardsInAuction[^1];
            if (!topCard.Revealed)
            {
                int conveyorValue = topCard.ConveyorBeltNumber;

                // Reveal that many cards, from the top downward
                // Example: if conveyorValue = 3, reveal the last 3 cards
                int revealCount = Math.Min(conveyorValue, cardsInAuction.Count);

                for (int i = 0; i < revealCount; i++)
                {
                    cardsInAuction[cardsInAuction.Count - 1 - i].Revealed = true;
                }
            }
        }

        /// <summary>
        /// Decides the winner for that auction, also handles ties
        /// </summary>
        public void AuctionWinner()
        {
            // Defensive checks
            if (cardsInPlay == null || cardsInPlay.Count == 0 || cardsInAuction == null || cardsInAuction.Count == 0)
                return;

            //question mark is for null warnings.
            RobotCard? winningCard = null;
            RobotCard? losingCard = null;

            // Determine the winning and losing cards
            foreach (var card in cardsInPlay)
            {
                if (winningCard == null || card.Power > winningCard.Power)
                {
                    losingCard = winningCard;
                    winningCard = card;
                }
                //Otherwise if it is a tie....
                else if (card.Power == winningCard.Power)
                {
                    // Chief Mechanic wins on tie
                    // My logic here is that currently selected will always be a player card, therefore I can just deem that if the iwnning winning card is the card that is currently
                    //selected, then I can add the winnings to Player1
                    if (Player1.currentlySelected == null)
                        return;

                    if (Player1.IsTurn)
                    {
                        winningCard = Player1.currentlySelected;

                        //A quick method to find the other card in cards in play, essentially saves me some nested if statements
                        //c => c != currentlySelectede just means it finds the first card that is not equal to currently Selected and assigns it to c, where c is then assigned to losingcard
                        losingCard = cardsInPlay.FirstOrDefault(c => c != Player1.currentlySelected);
                    }
                    else
                    {
                        winningCard = cardsInPlay.FirstOrDefault(c => c != Player1.currentlySelected);
                        losingCard = Player1.currentlySelected;
                    }

                    //No need to keep looping
                    break;
                }
            }

            // If no valid winner found, exit safely, I had to add a bunch of these null checks as I kept getting heaps of warnings :(
            if (winningCard == null)
                return;

            // Determine the auctioned card
            var auctionedCard = cardsInAuction[^1]; // top card (last one)

            // Assign delegates dynamically based who has the winning card.
            if (winningCard == Player1.currentlySelected)
            {
                //assigns the delegate the if else statement of adding cards to the corresponding decks.
                _awardCards = (auctionedCard, winningCard, losingCard) =>
                {
                    if (auctionedCard is ProductionUnitCard productionCard)
                    {
                        Player1.ProductionUnitCardsInHand.Add(productionCard);
                        Player1.CardsInHand.Add(winningCard);
                    }
                    else
                    {
                        Player1.CardsInHand.AddRange(new List<Card> { auctionedCard, winningCard });
                    }

                    if (losingCard != null)
                    {
                        losingCard.Revealed = false;
                        AI.DiscardPile.Add(losingCard);
                    }
                };

                //And decides on a message to display depending on who wins the auction round.
                _showResult = message => MessageBox.Show(message);
            }
            else
            {
                _awardCards = (auctionedCard, winningCard, losingCard) =>
                {
                    if (auctionedCard is ProductionUnitCard productionCard)
                    {
                        AI.ProductionUnitCardsInHand.Add(productionCard);
                        AI.CardsInHand.Add(winningCard);
                    }
                    else
                    {
                        AI.CardsInHand.AddRange(new List<Card> { auctionedCard, winningCard });
                    }

                    if (losingCard != null)
                    {
                        losingCard.Revealed = false;
                        Player1.DiscardPile.Add(losingCard);
                    }
                };

                _showResult = message => MessageBox.Show(message);
            }

            //Calls the delegates to award the cards to the correct players and displays a winning message or a losing
            //message depending on if you win or not.
            _awardCards?.Invoke(auctionedCard, winningCard, losingCard);
            _showResult?.Invoke(Player1.currentlySelected == winningCard
                ? "You won this auction!"
                : "You lost this auction.");

            // Remove top card from auction
            cardsInAuction.RemoveAt(cardsInAuction.Count - 1);

            // Change turns
            NextTurn();
        }

        /// <summary>
        /// Initiates the Auction Round Properties, this is a public property so that the form can access and start the auction round.
        /// </summary>
        public void AuctionRound()
        {
            //Clears the current play
            cardsInPlay.Clear();

            if (Player1.currentlySelected != null)
            {
                //Removes the currently selected card from the cards in hand, and adds it to the cards in play
                Player1.CardsInHand.Remove(Player1.currentlySelected);
                cardsInPlay.Add(Player1.currentlySelected);
            }

            //The AI will choose a card and play it
            AI.AIChooseCard(cardsInPlay);

            AuctionWinner(); //The winner is decided

            //Then if more cards need to be revealed on the conveyor belt, then they will be revealed.
            AuctionReveal();
        }

        /// <summary>
        /// Passes the chief mechanic spanner to the other player/AI
        /// </summary>
        private void NextTurn()
        {
            //Switches turns
            Player1.IsTurn = !Player1.IsTurn;
            AI.IsTurn = !AI.IsTurn;
        }

        /// <summary>
        /// Ends the producton round and starts the auction round.
        /// </summary>
        public void EndProduction()
        {
            //If its the final production round...
            if (deck.Count == 0)
            {
                //Calculates each players points
                int YourPoints = CalcPoints(Player1);
                int AIPoints = CalcPoints(AI);

                //Shows what each players points were
                MessageBox.Show("You got " + YourPoints + "Points!");
                MessageBox.Show("AI got " + AIPoints + "Points!");

                //Shows who wins
                if (YourPoints > AIPoints)
                    MessageBox.Show("You win!");
                else
                    MessageBox.Show("You lose....");

                //Restarts the game
                InitialiseGame();

                return;
            }

            //Otherwise just ends production
            DealCards();
            _Round = true;
            AuctionStart();
        }

        /// <summary>
        /// Calculates the points for each player
        /// </summary>
        /// <param name="player">The player who's points we are calculating.</param>
        /// <returns></returns>
        private int CalcPoints(Player player)
        {
            //points holder variable
            int points = 0;

            //Goes through each production unit
            foreach (ProductionUnitCard Prod in player.ProductionUnitCardsInHand)
            {
                //If the production unit has at least one widget assigned to it, then add the amount of points to the total score
                if (Prod.CompletedProduction)
                {
                    //Also adds x amount of completions (say a widget has been completed twice, then Prod.CompletedSets would be equal to 2
                    points += (Prod.Points * Prod.CompletedSets);
                }
                else
                {
                    //Otherwise removes the points off their total score, as the widget hasn't been completed yet.
                    points -= Prod.Points;
                }

                //Goes through each robot that makes up the widgets, and adds those points too
                foreach (RobotCard Rob in Prod.RobotCards)
                {
                    points += Rob.Points;
                }
            }

            //Finally adds up all the points of cards in the players hands.
            foreach (RobotCard Rob in player.CardsInHand)
            {
                points += Rob.Points;
            }

            //returns correct amount of points.
            return points;
        }
    }
}
