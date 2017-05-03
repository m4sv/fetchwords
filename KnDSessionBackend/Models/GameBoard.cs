using System.Collections.Generic;

namespace KodeNamesBackend.Models
{
    public class GameBoard
    {
        public GameBoard()
        {
            boardCardLayout =   new List<string>();
            revealedCards   =   new List<int>();
        }
        public GameBoard(GameBoard baseBoard)
        {
            boardSeed = baseBoard.boardSeed;
            boardCardLayout = baseBoard.boardCardLayout;
            revealedCards = baseBoard.revealedCards;
        }
        public string        boardSeed         { get; set; }
        public List<string>  boardCardLayout   { get; set; }
        public List<int>     revealedCards     { get; set; }
    }
}