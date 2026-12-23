namespace GrossesProjektPong.Models
{
    public class GameEngine
    {
        public Ball Ball { get; set; } = new Ball();

        public Paddle PaddleLeft { get; set; } = new Paddle();
        public Paddle PaddleRight { get; set; } = new Paddle();
        public int ScoreLeft { get; set; }
        public int ScoreRight { get; set; }
        public bool IsGameOver { get; set;  }
        public string? Winner { get; set; } = "";
        public GameSettings Settings { get; set; }

        
        public void Reset()
        {
            ScoreLeft = 0;
            ScoreRight = 0;
            IsGameOver = false;
            Winner = null;
            PaddleLeft.PositionX = 20;
            PaddleLeft.PositionY = (GameSettings.FieldHeight - PaddleLeft.Height) / 2;
            PaddleRight.PositionX= GameSettings.FieldWidth - PaddleRight.Width - 20;
            PaddleRight.PositionY = (GameSettings.FieldHeight - PaddleRight.Height) / 2;

        }

        public void ResetBall()
        {
        
            
            
           
            Ball.PositionX = (GameSettings.FieldWidth - Ball.Width) / 2;


        }



    }
}
