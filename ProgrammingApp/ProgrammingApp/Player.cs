namespace ProgrammingApp;

public class Player
{
    private readonly Position position;
    public Position Position { get { return position; } }
    private Direction direction;
    public Direction Direction { get { return direction; } }
    public Grid grid;

    public Player()
    {
        position = new Position(0, 0);
        direction = Direction.East;
    }

    public void Move(int amountSteps)
    {
        for (int i = 0; i < amountSteps; i++)
        {
            int x = position.X;
            int y = position.Y;

            switch (direction)
            {
                case Direction.North:
                    y--;
                    break;
                case Direction.East:
                    x++;
                    break;
                case Direction.South:
                    y++;
                    break;
                case Direction.West:
                    x--;
                    break;
            }

            if (grid != null && grid.HasExercise())
            {
                if (grid.IsOutsideGrid(x, y))
                    throw new GridEdgeException();

                if (grid.IsWall(x, y))
                    throw new WallAheadException();
            }

            position.X = x;
            position.Y = y;

            if (grid != null)
                grid.AddToPath();
        }
    }
    public void TurnLeft()
    {
        if (direction == Direction.North)
            direction = Direction.West;
        else if (direction == Direction.West)
            direction = Direction.South;
        else if (direction == Direction.South)
            direction = Direction.East;
        else if (direction == Direction.East)
            direction = Direction.North;
    }
    public void TurnRight()
    {
        if (direction == Direction.North)
            direction = Direction.East;
        else if (direction == Direction.East)
            direction = Direction.South;
        else if (direction == Direction.South)
            direction = Direction.West;
        else if (direction == Direction.West)
            direction = Direction.North;
    }

}
