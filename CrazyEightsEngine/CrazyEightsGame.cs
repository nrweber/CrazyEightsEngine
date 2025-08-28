using nic_weber.DeckOfCards;
namespace CrazyEightsEngine;


public enum GameState
{
    PlayCard,
    SelectSuit,
    GameOver
}

public enum Player
{
    One = 0,
    Two = 1,
    Three = 2,
    Four = 3
}


public class CrazyEightsGame {
    private static int StartingHandSize = 5;

    public int DrawPileCount { get => _drawPile.CardsInDeck; }

    public Card TopCard { get => _discardPile.Last(); }

    public GameState State { get; private set; } = GameState.PlayCard;

    public int NumberOfPlayers { get; init; }

    public Player CurrentPlayer { get; private set; }

    public Suits SelectedSuit { get; private set; } = Suits.Joker;

    private List<Card>[] _hands = new List<Card>[] { new(), new(), new(), new() };

    public IReadOnlyCollection<Card> PlayerOneHand { get { return _hands[(int)Player.One].AsReadOnly(); } }
    public IReadOnlyCollection<Card> PlayerTwoHand { get { return _hands[(int)Player.Two].AsReadOnly(); } }
    public IReadOnlyCollection<Card> PlayerThreeHand { get { return _hands[(int)Player.Three].AsReadOnly(); } }
    public IReadOnlyCollection<Card> PlayerFourHand { get { return _hands[(int)Player.Four].AsReadOnly(); } }

    public bool CanPass => _drawPile.CardsInDeck == 0 && _discardPile.Count == 1;
    public bool CanDraw => !CanPass;


    private StandardPokerDeck _drawPile = new(StartingStates.Standard52);
    private List<Card> _discardPile = new();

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

    public void SelectSuit(Suits suit)
    {
        SelectedSuit = suit;

        AdvanceGameState(true);
    }

    public bool DrawCard()
    {
        return DealCards(CurrentPlayer, 1);
    }

    public bool Pass()
    {
        if(CanPass)
        {
            AdvanceGameState();
            return true;
        }
        return false;
    }

    private bool DealCards(Player player, int numberOfCards)
    {
        var hand = _hands[(int)player];
        for (int j = 0; j < numberOfCards; j++)
        {
            if(_drawPile.CardsInDeck == 0)
            {
                while(_discardPile.Count > 1)
                {
                    _drawPile.PushBottom(_discardPile[_discardPile.Count-1]);
                    _discardPile.RemoveAt(_discardPile.Count-1);
                }
                _drawPile.Shuffle();
            }
            if(_drawPile.CardsInDeck != 0)
                hand.Add(_drawPile.Pop()!);
            else
                return false;
        }

        return true;
    }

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
