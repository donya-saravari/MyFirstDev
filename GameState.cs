using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyFirstDev
{
    public class GameState
    {
        public int Rows { get; }
        public int Cols { get; }
        public gridvalue[,] Grid { get; }
        public directions Dir { get; private set; }
        public int Score { get; private set; }
        public bool GameOver { get; private set; }
        private readonly LinkedList<directions> dirChanges = new LinkedList<directions>();
        private readonly LinkedList<Position> snakePosition = new LinkedList<Position>();
        private readonly Random random = new Random();
        public GameState(int rows, int cols)
        {
            Rows = rows;
            Cols = cols;
            Grid = new gridvalue[rows, cols];
            Dir = directions.right;
            AddSnake();
            AddFood();

        }
        private void AddSnake()
        {
            int r = Rows / 2;
            for (int c = 1; c <= 3; c++)
            {
                Grid[r, c] = gridvalue.snake;
                snakePosition.AddFirst(new Position(r, c));
            }
        }
        private IEnumerable<Position> EmptyPositions()
        {
            for (int r = 0; r < Rows; r++)
            {
                for (int c = 0; c < Cols; c++)
                {
                    if (Grid[r, c] == gridvalue.empty)
                    {
                        yield return new Position(r, c);
                    }
                }
            }
        }
        private void AddFood()
        {
            List<Position> empty = new List<Position>(EmptyPositions());
            if (empty.Count == 0)
            {
                return;
            }
            Position pos = empty[random.Next(empty.Count)];
            Grid[pos.Row, pos.Col] = gridvalue.food;
        }
        public Position HeadPosition()
        {
            return snakePosition.First.Value;
        }
        public Position TailPosition()
        {
            return snakePosition.Last.Value;
        }
        public IEnumerable<Position> SnakePosition()
        {
            return snakePosition;
        }
        private void AddHead(Position pos)
        {
            snakePosition.AddFirst(pos);
            Grid[pos.Row, pos.Col] = gridvalue.snake;
        }
        private void RemoveTail()
        {
            Position tail = snakePosition.Last.Value;
            Grid[tail.Row, tail.Col] = gridvalue.empty;
            snakePosition.RemoveLast();
        }
        private directions GetLastDirection()
        {
            if (dirChanges.Count == 0)
            {
                return Dir;
            }
            return dirChanges.Last.Value;
        }
        private bool CanChangeDirection(directions newDir)
        {
            if(dirChanges.Count == 2)
            {
                return false;
            }
            directions lastDir = GetLastDirection();
            return newDir != lastDir && newDir != lastDir.Opposite();
        }
        public void ChangeDirection(directions dir)
        {
            if (CanChangeDirection(dir))
            {
                dirChanges.AddLast(dir);
            }
        }
        public bool OutSideGrid(Position pos)
        {
            return pos.Row < 0 || pos.Row >= Rows || pos.Col < 0 || pos.Col >= Cols;
        }
        private gridvalue WillHit(Position newHeadPos)
        {
            if (OutSideGrid(newHeadPos))
            {
                return gridvalue.outside;
            }
            if(newHeadPos == TailPosition())
            {
                return gridvalue.empty;
            }
            return Grid[newHeadPos.Row, newHeadPos.Col];
        }
        public void Move()
        {
            if (dirChanges.Count > 0)
            {
                Dir = dirChanges.First.Value;
                dirChanges.RemoveFirst();
            }
            Position newHeadPos = HeadPosition().Translate(Dir);
            gridvalue hit = WillHit(newHeadPos);
            if( hit==gridvalue.outside || hit == gridvalue.snake)
            {
                GameOver = true;
            }else if (hit == gridvalue.empty)
            {
                RemoveTail();
                AddHead(newHeadPos);
            }else if(hit == gridvalue.food)
            {
                AddHead(newHeadPos);
                Score++;
                AddFood();
            }
        }
    }
}
