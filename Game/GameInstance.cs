using combot.Game;
using combot.Game.Items;
using System.Drawing;
using System.Numerics;
//using System.Windows.Forms;
public enum TileType
{
    None,
    StaticHazard,
    MovingHazard,
    Plant,
    Water,
    Wall,
    Movable,
    Fire,
    Chest,
    Player
}

public enum Direction {
    NoDirection,
    Left,
    Right,
    Up,
    Down
}
public class Map
{
    public Tile[][]? tiles = null;
    public Tile[][]? GetPartialList(int x1, int y1, int w, int h)
    {
        if (tiles == null) return null;
        var output = tiles.AsSpan().Slice(y1, h);
        for (int yi = 0; yi < h; yi++)
        {
            output[yi] = output[yi].AsSpan().Slice(x1, w).ToArray();
        }
        return output.ToArray();
    }
}
public struct Tile
{
    public TileType tile = TileType.None;
    public Direction facing = Direction.Right;
    public Direction moving = Direction.NoDirection;
    public Tile() { }
}


public class GameInstance
{
    public string saveName;
    int viewRadius = 5;
    Vector2 viewBox = new Vector2(5, 5);
    private Vector2 playerLocation;
    private Map map;
    private int Money;
    private Item[] inventory;
    private List<Item> KeyItems;

    private bool startedGame;
    private int startingInventorySlots = 12;

    public void startNewGame(string sn)
    {
        saveName = sn;
        inventory = new Item[startingInventorySlots];
        for (int i = 0; i < startingInventorySlots; i++)
        {
            inventory[i] = new EmptyItem();
        }
        KeyItems = new List<Item>();
        playerLocation = new Vector2(0);
        Money = 0;
        startedGame = true;
        createMap(12, 16);

    }
    public void moveTile(int x, int y) {
        var tile = map.tiles[x][y];
        var vecX = 0;
        var vecY = 0;
        switch (tile.moving) {
            case Direction.Left: {
                    vecX = -1;
                } break;
            case Direction.Right: {
                    vecX = 1;
                } break;
            case Direction.Up: {
                    vecY = -1;
                } break;
            case Direction.Down: {
                    vecY = 1;
                } break;
        }
        var newX = x + vecX;
        var newY = y + vecY;
        map.tiles[x][y] = new Tile();
        map.tiles[newX][newY] = tile;

    }

    public Item[] getInventory()
    {
        if (startedGame)
        {
            return inventory;
        }
        return null;
    }

    public void createMap(int width, int height)
    {
        map = new Map();
        map.tiles = new Tile[width][];
        for(int i = 0; i < map.tiles.Length; i++)
        {
            map.tiles[i] = new Tile[height];
        }
        addMapItem((int)playerLocation.X, (int)playerLocation.Y, TileType.Player);

    }

    public void addMapItem(int x, int y, TileType type)
    {
        Tile t = new Tile();
        t.tile = type;
        map.tiles[x][y] = t;
    }

    public TileType getTile(int x, int y)
    {
        return map.tiles[x][y].tile;
    }
    public bool movePlayer(Direction dir)
    {
        Vector2 playerPrev = playerLocation;
        addMapItem((int)playerLocation.X, (int)playerLocation.Y, TileType.None);
        switch (dir)
        {
            case Direction.Left:
                playerLocation.X -= 1;
                break;
            case Direction.Right:
                playerLocation.X += 1;
                break;
            case Direction.Up:
                playerLocation.Y += 1;
                break;
            case Direction.Down:
                playerLocation.Y -= 1;
                break;
        }
        if(getTile((int)playerLocation.X, (int)playerLocation.Y) != TileType.None)
        {
            playerLocation = playerPrev;
        }
        addMapItem((int)playerLocation.X, (int)playerLocation.Y, TileType.Player);
        return true;
    }

    public string renderImage()
    {
        string theReturned = "";
        foreach(var row in map.tiles)
        {
            foreach(var tile in row)
            {
                switch(tile.tile)
                {
                    case TileType.None:
                        theReturned += "⬛";
                        break;
                    case TileType.Player:
                        theReturned += "🦷";
                        break;
                    default:
                        theReturned += "?";
                        break;
                }
            }
            theReturned += "\n";
        }
        return theReturned;
    }
}