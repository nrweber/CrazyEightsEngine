using nic_weber.DeckOfCards;
namespace CrazyEightsEngine;

/// <summary>
/// Represents the current state of the Crazy Eights game.
/// </summary>
public enum GameState
{
    /// <summary>
    /// Player needs to play a card or draw/pass.
    /// </summary>
    PlayCard,
    /// <summary>
    /// Player needs to select a suit after playing an eight.
    /// </summary>
    SelectSuit,
    /// <summary>
    /// Game has ended (a player has no cards left).
    /// </summary>
    GameOver
}

/// <summary>
/// Represents the players in the game.
/// </summary>
public enum Player
{
    One = 0,
    Two = 1,
    Three = 2,
    Four = 3
}

/// <summary>
/// Manages a game of Crazy Eights for 2-4 players.
/// </summary>
public class CrazyEightsGame {

    /// <summary>
    /// Gets the number of cards remaining in the draw pile.
    /// </summary>
    public int DrawPileCount { get => _drawPile.CardsInDeck; }

    /// <summary>
    /// Gets the top card on the discard pile.
    /// </summary>
    public Card TopCard { get => _discardPile.Last(); }

    /// <summary>
    /// Gets the current state of the game.
    /// </summary>
    public GameState State { get; private set; } = GameState.PlayCard;

    /// <summary>
    /// Gets the number of players in the game (2-4).
    /// </summary>
    public int NumberOfPlayers { get; init; }

    /// <summary>
    /// Gets the player whose turn it currently is.
    /// </summary>
    public Player CurrentPlayer { get; private set; }

    /// <summary>
    /// Gets the suit selected when an eight was played. Default is Joker when no suit is selected.
    /// </summary>
    public Suits SelectedSuit { get; private set; } = Suits.Joker;

    private List<Card>[] _hands = new List<Card>[] { new(), new(), new(), new() };

    /// <summary>
    /// Gets Player One's hand as a read-only collection.
    /// </summary>
    public IReadOnlyCollection<Card> PlayerOneHand { get { return _hands[(int)Player.One].AsReadOnly(); } }

    /// <summary>
    /// Gets Player Two's hand as a read-only collection.
    /// </summary>
    public IReadOnlyCollection<Card> PlayerTwoHand { get { return _hands[(int)Player.Two].AsReadOnly(); } }

    /// <summary>
    /// Gets Player Three's hand as a read-only collection.
    /// </summary>
    public IReadOnlyCollection<Card> PlayerThreeHand { get { return _hands[(int)Player.Three].AsReadOnly(); } }

    /// <summary>
    /// Gets Player Four's hand as a read-only collection.
    /// </summary>
    public IReadOnlyCollection<Card> PlayerFourHand { get { return _hands[(int)Player.Four].AsReadOnly(); } }

    /// <summary>
    /// Gets whether the current player can pass their turn (when draw pile is empty and only one card in discard pile).
    /// </summary>
    public bool CanPass => _drawPile.CardsInDeck == 0 && _discardPile.Count == 1;

    /// <summary>
    /// Gets whether the current player can draw a card (inverse of CanPass).
    /// </summary>
    public bool CanDraw => !CanPass;

    private static int StartingHandSize = 5;
    private StandardPokerDeck _drawPile = new(StartingStates.Standard52);
    private List<Card> _discardPile = new();

    /// <summary>
    /// Initializes a new Crazy Eights game.
    /// </summary>
    /// <param name="numPlayers">Number of players (2-4).</param>
    /// <param name="startingDeck">Optional starting deck. If null, a shuffled standard 52-card deck is used.</param>
    /// <param name="firstPlayer">Optional player who goes first. Default is Player.One.</param>
    /// <exception cref="ArgumentException">Thrown when numPlayers is not 2-4 or deck doesn't have enough cards.</exception>
    public CrazyEightsGame(int numPlayers, StandardPokerDeck? startingDeck = null, Player firstPlayer = Player.One)
    {
        if (numPlayers < 2 || numPlayers > 4)
        {
            throw new ArgumentException("Number of players must be from 2 to 4");
        }

        NumberOfPlayers = numPlayers;

        CurrentPlayer = firstPlayer;

        if (startingDeck is null)
        {
            _drawPile = new(StartingStates.Standard52);
            _drawPile.Shuffle();
        }
        else
        {
            if(_drawPile.CardsInDeck < (numPlayers*StartingHandSize)+1)
            {
                throw new ArgumentException("Given deck does not have enough cards to start game");
            }

            _drawPile = new(StartingStates.Empty);
            foreach(var c in startingDeck)
            {
                _drawPile.PushBottom(c);
            }
        }


        DealCards(Player.One, StartingHandSize);
        DealCards(Player.Two, StartingHandSize);
        if (numPlayers >= 3)
        {
            DealCards(Player.Three, StartingHandSize);
        }

        if (numPlayers >= 4)
        {
            DealCards(Player.Four, StartingHandSize);
        }

        // Should be able to not have a card here because of the check above but
        // just in case, this will throw and error if thre is not a card to put on top of the _discardPile.
        _discardPile.Add(_drawPile.Pop() ?? throw new ArgumentException("Deck did not have enough cards"));
    }

    /// <summary>
    /// Attempts to play a card from the current player's hand.
    /// </summary>
    /// <param name="card">The card to play.</param>
    /// <returns>True if the card was successfully played, false otherwise.</returns>
    public bool Play(Card card)
    {
        if(State != GameState.PlayCard)
        {
            return false;
        }

        var hand = _hands[(int)CurrentPlayer];
        if (!hand.Contains(card))
        {
            return false;
        }


        var topCard = TopCard;


        // If the new card is an eight
        // If the top card is an eight and the suit of new card matches selected suit
        // else if new card value or suit matches the top card value or suit
        if(card.Value == Values.Eight ||  ( topCard.Value == Values.Eight && card.Suit == SelectedSuit) || ( topCard.Value != Values.Eight && (card.Suit == topCard.Suit || card.Value == topCard.Value)))
        {
            _discardPile.Add(card);
            hand.Remove(card);

            AdvanceGameState();

            return true;
        }

        // Anything can not be played
        return false;
    }

    /// <summary>
    /// Selects a suit after playing an eight card.
    /// </summary>
    /// <param name="suit">The suit to select for the next player.</param>
    public void SelectSuit(Suits suit)
    {
        SelectedSuit = suit;

        AdvanceGameState(true);
    }

    /// <summary>
    /// Draws a card for the current player.
    /// </summary>
    /// <returns>True if a card was successfully drawn, false if no cards are available.</returns>
    public void DrawCard()
    {
        DealCards(CurrentPlayer, 1);
    }

    /// <summary>
    /// Allows the current player to pass their turn when no cards can be drawn.
    /// </summary>
    /// <returns>True if the pass was successful, false if passing is not allowed.</returns>
    public bool Pass()
    {
        if(CanPass)
        {
            AdvanceGameState();
            return true;
        }
        return false;
    }

    /// <summary>
    /// Deals cards to a specified player from the draw pile. Also, if the draw pile is empty
    /// after dealing a card, the discard pile is shuffled and added to the draw pile (besides the
    /// top card.
    /// </summary>
    /// <param name="player">The player to deal cards to.</param>
    /// <param name="numberOfCards">The number of cards to deal.</param>
    private void DealCards(Player player, int numberOfCards)
    {
        var hand = _hands[(int)player];
        for (int j = 0; j < numberOfCards; j++)
        {
            if(_drawPile.CardsInDeck != 0)
            {
                hand.Add(_drawPile.Pop() ?? throw new InvalidDataException("how is the deck empty on a draw"));

                // Shuffle the discard pile int to the draw pile if there are no cards left
                if(_drawPile.CardsInDeck == 0)
                {
                    while(_discardPile.Count > 1)
                    {
                        _drawPile.PushBottom(_discardPile[0]);
                        _discardPile.RemoveAt(0);
                    }
                    _drawPile.Shuffle();
                }
            }
        }
    }

    /// <summary>
    /// Advances the game state after a player action.
    /// </summary>
    /// <param name="onSuitSelected">True if this is called after selecting a suit, false otherwise.</param>
    private void AdvanceGameState(bool onSuitSelected = false)
    {
        if(_hands[(int)CurrentPlayer].Count == 0)
        {
            State = GameState.GameOver;
        }
        else if(!onSuitSelected && TopCard.Value == Values.Eight)
        {
            State = GameState.SelectSuit;
        }
        else
        {
            State = GameState.PlayCard;
            CurrentPlayer = (Player)(((int)CurrentPlayer + 1) % NumberOfPlayers);
        }
    }


}
