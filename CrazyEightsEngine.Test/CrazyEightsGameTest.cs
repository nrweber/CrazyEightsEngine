using nic_weber.DeckOfCards;
namespace CrazyEightsEngine.Test;

public class UnitTest1
{
    [Fact]
    public void GameStateDefaultsToRunning()
    {
        CrazyEightsGame game = new(2);

        Assert.Equal(GameState.PlayCard, game.State);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(5)]
    [InlineData(7)]
    public void NewGameCanOnlyHaveTwoToFourPlayers_NegativeTest(int numPlayers)
    {
        Assert.Throws<ArgumentException>(() =>
        {
            CrazyEightsGame game = new(numPlayers);
        });

    }

    [Fact]
    public void OnStartAllPlayersAreDealtFiveCards_twoPlayers()
    {
        CrazyEightsGame game = new(2);

        // Dealt Cards
        Assert.Equal(5, game.PlayerOneHand.Count);
        Assert.Equal(5, game.PlayerTwoHand.Count);

        // No Cards
        Assert.Empty(game.PlayerThreeHand);
        Assert.Empty(game.PlayerFourHand);
    }

    [Fact]
    public void OnStartAllPlayersAreDealtFiveCards_threePlayers()
    {
        CrazyEightsGame game = new(3);

        // Dealt Cards
        Assert.Equal(5, game.PlayerOneHand.Count);
        Assert.Equal(5, game.PlayerTwoHand.Count);
        Assert.Equal(5, game.PlayerThreeHand.Count);

        // No Cards
        Assert.Empty(game.PlayerFourHand);
    }

    [Fact]
    public void OnStartAllPlayersAreDealtFiveCards_fourPlayers()
    {
        CrazyEightsGame game = new(4);

        // Dealt Cards
        Assert.Equal(5, game.PlayerOneHand.Count);
        Assert.Equal(5, game.PlayerTwoHand.Count);
        Assert.Equal(5, game.PlayerThreeHand.Count);
        Assert.Equal(5, game.PlayerFourHand.Count);
    }

    [Fact]
    public void OnStartTopCardIsDealt()
    {
        CrazyEightsGame game = new(2);

        // Test is to make sure that this does not throw
        var card = game.TopCard;
        Assert.IsType<Card>(card);
    }


    [Fact]
    public void TestPlaysOne()
    {
        CrazyEightsGame game = new(2, CreateTestGameDeck_TwoPlayers());

        Assert.Equal(Player.One, game.CurrentPlayer);

        // Cannot play a legal card that is not in the players hand
        Assert.Equal(new Card(Suits.Club, Values.Seven), game.TopCard);
        Assert.False(game.Play(new Card(Suits.Club, Values.Queen)));


        // Cannont play 3 of Spades as it does not much suit or number
        Assert.False(game.Play(new Card(Suits.Spade, Values.Three)));

        // Can Play the Club on the Club
        Assert.True(game.Play(new Card(Suits.Club, Values.Ace)));
        Assert.Equal(new Card(Suits.Club, Values.Ace), game.TopCard);
        Assert.DoesNotContain(new Card(Suits.Club, Values.Ace), game.PlayerOneHand);
        Assert.Equal(Player.Two, game.CurrentPlayer);


        Assert.Equal(Player.Two, game.CurrentPlayer);

        // Player Two cannot play Six of Spades
        Assert.False(game.Play(new Card(Suits.Spade, Values.Six)));

        // Player Two can play the Ace of Hearts
        Assert.True(game.Play(new Card(Suits.Heart, Values.Ace)));
        Assert.Equal(new Card(Suits.Heart, Values.Ace), game.TopCard);
        Assert.DoesNotContain(new Card(Suits.Heart, Values.Ace), game.PlayerTwoHand);
        Assert.Equal(Player.One, game.CurrentPlayer);


        // Player One Draws cards
        Assert.DoesNotContain(new Card(Suits.Diamond, Values.Eight), game.PlayerOneHand);
        Assert.DoesNotContain(new Card(Suits.Diamond, Values.King), game.PlayerOneHand);
        game.DrawCard();
        Assert.Contains(new Card(Suits.Diamond, Values.Eight), game.PlayerOneHand);
        game.DrawCard();
        Assert.Contains(new Card(Suits.Diamond, Values.King), game.PlayerOneHand);

        // Player One Plays and Eight
        Assert.True(game.Play(new Card(Suits.Diamond, Values.Eight)));
        Assert.Equal(GameState.SelectSuit, game.State);
        Assert.Equal(Player.One, game.CurrentPlayer); // Stays on player one


        // Cannot play a valid card
        Assert.False(game.Play(new Card(Suits.Diamond, Values.King)));


        // Select a Suit
        game.SelectSuit(Suits.Heart);
        Assert.Equal(GameState.PlayCard, game.State);
        Assert.Equal(Player.Two, game.CurrentPlayer);

        // Cannot play a Dimaond
        Assert.False(game.Play(new Card(Suits.Diamond, Values.Four)));
        Assert.True(game.Play(new Card(Suits.Heart, Values.Three)));
    }


    [Fact]
    public void DrawAllShufflesPlayedCardsIntoDrawDeck_DrawEmptyDoesNothing_PassPlayIfCannotDraw()
    {
        CrazyEightsGame game = new(2, CreateTestGameDeck_TwoPlayers());

        Assert.True(game.Play(new Card(Suits.Club, Values.Ace)));
        Assert.True(game.Play(new Card(Suits.Heart, Values.Ace)));

        // The player can not pass because there are cards to draw
        Assert.True(game.CanDraw);
        Assert.False(game.CanPass);
        Assert.False(game.Pass());

        Assert.Equal(2, game.DrawPileCount);
        Assert.Equal(4, game.PlayerOneHand.Count);
        Assert.True(game.DrawCard());
        Assert.Equal(1, game.DrawPileCount);
        Assert.Equal(5, game.PlayerOneHand.Count);
        Assert.True(game.DrawCard());
        Assert.Equal(0, game.DrawPileCount);
        Assert.Equal(6, game.PlayerOneHand.Count);

        // The player can not pass because there are cards to draw (after the discard is shuffled in)
        Assert.True(game.CanDraw);
        Assert.False(game.CanPass);
        Assert.False(game.Pass());

        // This call to draw will shuffle the discards into the draw pile
        Assert.True(game.DrawCard());
        Assert.Equal(1, game.DrawPileCount);
        Assert.Equal(7, game.PlayerOneHand.Count);
        Assert.True(game.DrawCard());
        Assert.Equal(0, game.DrawPileCount);
        Assert.Equal(8, game.PlayerOneHand.Count);


        // Calling draw card even though there is nothing in the draw pile
        // does nothing. No exception even. Just returns false.
        Assert.False(game.DrawCard());
        Assert.Equal(0, game.DrawPileCount);
        Assert.Equal(8, game.PlayerOneHand.Count);


        //Now that the draw pile is empty, the player can pass
        Assert.False(game.CanDraw);
        Assert.True(game.CanPass);
        Assert.Equal(Player.One, game.CurrentPlayer);
        Assert.True(game.Pass());
        Assert.Equal(Player.Two, game.CurrentPlayer);
        Assert.True(game.Pass());
        Assert.Equal(Player.One, game.CurrentPlayer);

    }

    [Fact]
    public void IfGivenDeckDoesNotContainEnoughCards_ExceptionIsThrown()
    {
        var deck = new StandardPokerDeck(StartingStates.Empty);
        Assert.Throws<ArgumentException>( () => new CrazyEightsGame(2, deck) );

        deck.PushBottom(new Card(Suits.Heart, Values.Ace));
        Assert.Throws<ArgumentException>( () => new CrazyEightsGame(2, deck) );

        deck.PushBottom(new Card(Suits.Heart, Values.Two));
        Assert.Throws<ArgumentException>( () => new CrazyEightsGame(2, deck) );

        deck.PushBottom(new Card(Suits.Heart, Values.Three));
        Assert.Throws<ArgumentException>( () => new CrazyEightsGame(2, deck) );

        deck.PushBottom(new Card(Suits.Heart, Values.Four));
        Assert.Throws<ArgumentException>( () => new CrazyEightsGame(2, deck) );

        deck.PushBottom(new Card(Suits.Heart, Values.Five));
        Assert.Throws<ArgumentException>( () => new CrazyEightsGame(2, deck) );

        deck.PushBottom(new Card(Suits.Heart, Values.Six));
        Assert.Throws<ArgumentException>( () => new CrazyEightsGame(2, deck) );

        deck.PushBottom(new Card(Suits.Heart, Values.Seven));
        Assert.Throws<ArgumentException>( () => new CrazyEightsGame(2, deck) );

        deck.PushBottom(new Card(Suits.Heart, Values.Eight));
        Assert.Throws<ArgumentException>( () => new CrazyEightsGame(2, deck) );

        deck.PushBottom(new Card(Suits.Heart, Values.Nine));
        Assert.Throws<ArgumentException>( () => new CrazyEightsGame(2, deck) );

        deck.PushBottom(new Card(Suits.Heart, Values.Ten));
        Assert.Throws<ArgumentException>( () => new CrazyEightsGame(2, deck) );

        deck.PushBottom(new Card(Suits.Heart, Values.Jack));
        var game = new CrazyEightsGame(2, deck); // Does not throw
        Assert.Throws<ArgumentException>( () => new CrazyEightsGame(3, deck) );


        deck.PushBottom(new Card(Suits.Spade, Values.Ace));
        Assert.Throws<ArgumentException>( () => new CrazyEightsGame(3, deck) );

        deck.PushBottom(new Card(Suits.Spade, Values.Two));
        Assert.Throws<ArgumentException>( () => new CrazyEightsGame(3, deck) );

        deck.PushBottom(new Card(Suits.Spade, Values.Three));
        Assert.Throws<ArgumentException>( () => new CrazyEightsGame(3, deck) );

        deck.PushBottom(new Card(Suits.Spade, Values.Four));
        Assert.Throws<ArgumentException>( () => new CrazyEightsGame(3, deck) );

        deck.PushBottom(new Card(Suits.Spade, Values.Five));
        var game2 = new CrazyEightsGame(3, deck); // Does not throw
        Assert.Throws<ArgumentException>( () => new CrazyEightsGame(4, deck) );


        deck.PushBottom(new Card(Suits.Club, Values.Ace));
        Assert.Throws<ArgumentException>( () => new CrazyEightsGame(4, deck) );

        deck.PushBottom(new Card(Suits.Club, Values.Two));
        Assert.Throws<ArgumentException>( () => new CrazyEightsGame(4, deck) );

        deck.PushBottom(new Card(Suits.Club, Values.Three));
        Assert.Throws<ArgumentException>( () => new CrazyEightsGame(4, deck) );

        deck.PushBottom(new Card(Suits.Club, Values.Four));
        Assert.Throws<ArgumentException>( () => new CrazyEightsGame(4, deck) );

        deck.PushBottom(new Card(Suits.Club, Values.Five));
        var game3 = new CrazyEightsGame(4, deck); // Does not throw


        var game4 = new CrazyEightsGame(4, new StandardPokerDeck(StartingStates.Standard52));
    }

    [Theory]
    [InlineData(Player.One)]
    [InlineData(Player.Two)]
    [InlineData(Player.Three)]
    [InlineData(Player.Four)]
    public void CanSetWhoPlaysFirst(Player p)
    {
        var game = new CrazyEightsGame(4, firstPlayer:p);
        Assert.Equal(p, game.CurrentPlayer);
    }



    [Fact]
    public void PlayerOneWin()
    {
        var deck = new StandardPokerDeck(StartingStates.Empty);

        // Player One cards
        deck.PushBottom(new Card(Suits.Heart, Values.Ace));
        deck.PushBottom(new Card(Suits.Spade, Values.Two));
        deck.PushBottom(new Card(Suits.Heart, Values.Three));
        deck.PushBottom(new Card(Suits.Spade, Values.Four));
        deck.PushBottom(new Card(Suits.Heart, Values.Five));

        // Player Two cards
        deck.PushBottom(new Card(Suits.Spade, Values.Ace));
        deck.PushBottom(new Card(Suits.Heart, Values.Two));
        deck.PushBottom(new Card(Suits.Spade, Values.Three));
        deck.PushBottom(new Card(Suits.Heart, Values.Four));
        deck.PushBottom(new Card(Suits.Spade, Values.Five));

        // First flipped card
        deck.PushBottom(new Card(Suits.Heart, Values.Seven));

        // Create Game with the given deck
        CrazyEightsGame game = new(2, deck);



        Assert.True(game.Play(new Card(Suits.Heart, Values.Ace))); // P1
        Assert.True(game.Play(new Card(Suits.Spade, Values.Ace))); // P2

        Assert.True(game.Play(new Card(Suits.Spade, Values.Two))); // P1
        Assert.True(game.Play(new Card(Suits.Heart, Values.Two))); // P2

        Assert.True(game.Play(new Card(Suits.Heart, Values.Three))); // P1
        Assert.True(game.Play(new Card(Suits.Spade, Values.Three))); // P2

        Assert.True(game.Play(new Card(Suits.Spade, Values.Four))); // P1
        Assert.True(game.Play(new Card(Suits.Heart, Values.Four))); // P2

        Assert.True(game.Play(new Card(Suits.Heart, Values.Five))); // P1

        // Game Should be over now
        Assert.Equal(GameState.GameOver, game.State);
        Assert.Equal(Player.One, game.CurrentPlayer);
    }


    [Fact]
    public void PlayerTwoWin()
    {
        var deck = new StandardPokerDeck(StartingStates.Empty);

        // Player One cards
        deck.PushBottom(new Card(Suits.Heart, Values.Ace));
        deck.PushBottom(new Card(Suits.Spade, Values.Two));
        deck.PushBottom(new Card(Suits.Heart, Values.Three));
        deck.PushBottom(new Card(Suits.Spade, Values.Four));
        deck.PushBottom(new Card(Suits.Club, Values.Five));

        // Player Two cards
        deck.PushBottom(new Card(Suits.Spade, Values.Ace));
        deck.PushBottom(new Card(Suits.Heart, Values.Two));
        deck.PushBottom(new Card(Suits.Spade, Values.Three));
        deck.PushBottom(new Card(Suits.Heart, Values.Four));
        deck.PushBottom(new Card(Suits.Spade, Values.Five));

        // First flipped card
        deck.PushBottom(new Card(Suits.Heart, Values.Seven));

        // Draw Cards
        deck.PushBottom(new Card(Suits.Heart, Values.Five));

        // Create Game with the given deck
        CrazyEightsGame game = new(2, deck);



        Assert.True(game.Play(new Card(Suits.Heart, Values.Ace))); // P1
        Assert.True(game.Play(new Card(Suits.Spade, Values.Ace))); // P2

        Assert.True(game.Play(new Card(Suits.Spade, Values.Two))); // P1
        Assert.True(game.Play(new Card(Suits.Heart, Values.Two))); // P2

        Assert.True(game.Play(new Card(Suits.Heart, Values.Three))); // P1
        Assert.True(game.Play(new Card(Suits.Spade, Values.Three))); // P2

        Assert.True(game.Play(new Card(Suits.Spade, Values.Four))); // P1
        Assert.True(game.Play(new Card(Suits.Heart, Values.Four))); // P2

        // P1 cannot play last card and has to draw
        Assert.False(game.Play(new Card(Suits.Club, Values.Five))); // P1
        game.DrawCard(); // P1
        Assert.True(game.Play(new Card(Suits.Heart, Values.Five))); // P1

        Assert.True(game.Play(new Card(Suits.Spade, Values.Five))); // P2

        // Game Should be over now
        Assert.Equal(GameState.GameOver, game.State);
        Assert.Equal(Player.Two, game.CurrentPlayer);
    }

    [Fact]
    public void PlayerThreeWin()
    {
        var deck = new StandardPokerDeck(StartingStates.Empty);

        // Player One cards
        deck.PushBottom(new Card(Suits.Heart, Values.Ace));
        deck.PushBottom(new Card(Suits.Diamond, Values.Two));
        deck.PushBottom(new Card(Suits.Club, Values.Three));
        deck.PushBottom(new Card(Suits.Diamond, Values.Four));
        deck.PushBottom(new Card(Suits.Spade, Values.Five));

        // Player Two cards
        deck.PushBottom(new Card(Suits.Spade, Values.Ace));
        deck.PushBottom(new Card(Suits.Heart, Values.Two));
        deck.PushBottom(new Card(Suits.Spade, Values.Three));
        deck.PushBottom(new Card(Suits.Heart, Values.Four));
        deck.PushBottom(new Card(Suits.Diamond, Values.Five));

        // Player Three cards
        deck.PushBottom(new Card(Suits.Diamond, Values.Ace));
        deck.PushBottom(new Card(Suits.Club, Values.Two));
        deck.PushBottom(new Card(Suits.Diamond, Values.Three));
        deck.PushBottom(new Card(Suits.Club, Values.Four));
        deck.PushBottom(new Card(Suits.Diamond, Values.Five));

        // First flipped card
        deck.PushBottom(new Card(Suits.Heart, Values.Seven));

        // Draw Cards
        deck.PushBottom(new Card(Suits.Club, Values.Nine));
        deck.PushBottom(new Card(Suits.Club, Values.Five));

        // Create Game with the given deck
        CrazyEightsGame game = new(3, deck);

        Assert.True(game.Play(new Card(Suits.Heart, Values.Ace))); // P1
        Assert.True(game.Play(new Card(Suits.Spade, Values.Ace))); // P2
        Assert.True(game.Play(new Card(Suits.Diamond, Values.Ace))); // P3

        Assert.True(game.Play(new Card(Suits.Diamond, Values.Two))); // P1
        Assert.True(game.Play(new Card(Suits.Heart, Values.Two))); // P2
        Assert.True(game.Play(new Card(Suits.Club, Values.Two))); // P3

        Assert.True(game.Play(new Card(Suits.Club, Values.Three))); // P1
        Assert.True(game.Play(new Card(Suits.Spade, Values.Three))); // P2
        Assert.True(game.Play(new Card(Suits.Diamond, Values.Three))); // P3

        Assert.True(game.Play(new Card(Suits.Diamond, Values.Four))); // P1
        Assert.True(game.Play(new Card(Suits.Heart, Values.Four))); // P2
        Assert.True(game.Play(new Card(Suits.Club, Values.Four))); // P3


        // P1 and P2 cannot play last cards and have to draw
        Assert.False(game.Play(new Card(Suits.Spade, Values.Five))); // P1
        game.DrawCard(); // P1
        Assert.True(game.Play(new Card(Suits.Club, Values.Nine))); // P1

        Assert.False(game.Play(new Card(Suits.Diamond, Values.Five))); // P2
        game.DrawCard(); // P2
        Assert.True(game.Play(new Card(Suits.Club, Values.Five))); // P2

        Assert.True(game.Play(new Card(Suits.Diamond, Values.Five))); // P3

        // Game Should be over now
        Assert.Equal(GameState.GameOver, game.State);
        Assert.Equal(Player.Three, game.CurrentPlayer);
    }

    [Fact]
    public void PlayerFourWin()
    {
        var deck = new StandardPokerDeck(StartingStates.Empty);

        // Player One cards
        deck.PushBottom(new Card(Suits.Heart, Values.Ace));
        deck.PushBottom(new Card(Suits.Club, Values.Two));
        deck.PushBottom(new Card(Suits.Diamond, Values.Three));
        deck.PushBottom(new Card(Suits.Spade, Values.Four));
        deck.PushBottom(new Card(Suits.Heart, Values.Five));

        // Player Two cards
        deck.PushBottom(new Card(Suits.Spade, Values.Ace));
        deck.PushBottom(new Card(Suits.Heart, Values.Two));
        deck.PushBottom(new Card(Suits.Club, Values.Three));
        deck.PushBottom(new Card(Suits.Diamond, Values.Four));
        deck.PushBottom(new Card(Suits.Spade, Values.Five));

        // Player Three cards
        deck.PushBottom(new Card(Suits.Diamond, Values.Ace));
        deck.PushBottom(new Card(Suits.Spade, Values.Two));
        deck.PushBottom(new Card(Suits.Heart, Values.Three));
        deck.PushBottom(new Card(Suits.Club, Values.Four));
        deck.PushBottom(new Card(Suits.Diamond, Values.Five));

        // Player Four cards
        deck.PushBottom(new Card(Suits.Club, Values.Ace));
        deck.PushBottom(new Card(Suits.Diamond, Values.Two));
        deck.PushBottom(new Card(Suits.Spade, Values.Three));
        deck.PushBottom(new Card(Suits.Club, Values.Six));
        deck.PushBottom(new Card(Suits.Club, Values.Five));

        // First flipped card
        deck.PushBottom(new Card(Suits.Heart, Values.Seven));

        // Draw Cards
        deck.PushBottom(new Card(Suits.Club, Values.Nine));
        deck.PushBottom(new Card(Suits.Club, Values.Ten));
        deck.PushBottom(new Card(Suits.Club, Values.Jack));

        // Create Game with the given deck
        CrazyEightsGame game = new(4, deck);

        Assert.True(game.Play(new Card(Suits.Heart, Values.Ace))); // P1
        Assert.True(game.Play(new Card(Suits.Spade, Values.Ace))); // P2
        Assert.True(game.Play(new Card(Suits.Diamond, Values.Ace))); // P3
        Assert.True(game.Play(new Card(Suits.Club, Values.Ace))); // P4

        Assert.True(game.Play(new Card(Suits.Club, Values.Two))); // P1
        Assert.True(game.Play(new Card(Suits.Heart, Values.Two))); // P2
        Assert.True(game.Play(new Card(Suits.Spade, Values.Two))); // P3
        Assert.True(game.Play(new Card(Suits.Diamond, Values.Two))); // P4

        Assert.True(game.Play(new Card(Suits.Diamond, Values.Three))); // P1
        Assert.True(game.Play(new Card(Suits.Club, Values.Three))); // P2
        Assert.True(game.Play(new Card(Suits.Heart, Values.Three))); // P3
        Assert.True(game.Play(new Card(Suits.Spade, Values.Three))); // P4

        Assert.True(game.Play(new Card(Suits.Spade, Values.Four))); // P1
        Assert.True(game.Play(new Card(Suits.Diamond, Values.Four))); // P2
        Assert.True(game.Play(new Card(Suits.Club, Values.Four))); // P3
        Assert.True(game.Play(new Card(Suits.Club, Values.Six))); // P4


        // P1, P2 and P2 cannot play last cards and have to draw
        Assert.False(game.Play(new Card(Suits.Heart, Values.Five))); // P1
        game.DrawCard(); // P1
        Assert.True(game.Play(new Card(Suits.Club, Values.Nine))); // P1

        Assert.False(game.Play(new Card(Suits.Spade, Values.Five))); // P2
        game.DrawCard(); // P2
        Assert.True(game.Play(new Card(Suits.Club, Values.Ten))); // P2

        Assert.False(game.Play(new Card(Suits.Diamond, Values.Five))); // P3
        game.DrawCard(); // P3
        Assert.True(game.Play(new Card(Suits.Club, Values.Jack))); // P3

        Assert.True(game.Play(new Card(Suits.Club, Values.Five))); // P4

        // Game Should be over now
        Assert.Equal(GameState.GameOver, game.State);
        Assert.Equal(Player.Four, game.CurrentPlayer);
    }


    private StandardPokerDeck CreateTestGameDeck_TwoPlayers()
    {
        var deck = new StandardPokerDeck(StartingStates.Empty);

        // Player One
        deck.PushBottom(new Card(Suits.Club, Values.Ace));
        deck.PushBottom(new Card(Suits.Club, Values.Two));
        deck.PushBottom(new Card(Suits.Spade, Values.Three));
        deck.PushBottom(new Card(Suits.Heart, Values.Two));
        deck.PushBottom(new Card(Suits.Diamond, Values.Seven));

        // Player Two
        deck.PushBottom(new Card(Suits.Heart, Values.Ace));
        deck.PushBottom(new Card(Suits.Heart, Values.Three));
        deck.PushBottom(new Card(Suits.Diamond, Values.Four));
        deck.PushBottom(new Card(Suits.Diamond, Values.Five));
        deck.PushBottom(new Card(Suits.Spade, Values.Six));

        // Discard Card
        deck.PushBottom(new Card(Suits.Club, Values.Seven));

        // Draw Cards
        deck.PushBottom(new Card(Suits.Diamond, Values.Eight));
        deck.PushBottom(new Card(Suits.Diamond, Values.King));

        return deck;
    }

}
