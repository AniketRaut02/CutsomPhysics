using UnityEngine;
using System.Collections.Generic;

public class SpatialGrid 
{
    private float cellSize;
    private Dictionary<Vector3Int, List<PhysicsBody>> grid = new Dictionary<Vector3Int, List<PhysicsBody>>();

    public SpatialGrid(float size)
    {
        cellSize = size;
    }

    public Vector3Int GetCell(Vector3 pos)
    {
        return new Vector3Int(
            Mathf.FloorToInt(pos.x / cellSize),
            Mathf.FloorToInt(pos.y / cellSize),
            Mathf.FloorToInt(pos.z / cellSize));
    }

    public void Clear()
    {
        grid.Clear();
    }

    public void Add(PhysicsBody body)
    {
        Vector3Int cell = GetCell(body.position);
        if (!grid.ContainsKey(cell))
        {
            grid[cell] = new List<PhysicsBody>();
        }
        grid[cell].Add(body);
    }

    public List<PhysicsBody> GetBodiesInCell(Vector3Int cell)
    {
        return grid.ContainsKey(cell) ? grid[cell] : null;
    }
    public IEnumerable<Vector3Int> GetActiveCells()
    {
        return grid.Keys;
    }

    // Add this to help draw the center of each cell
    public Vector3 GetCellCenter(Vector3Int cell)
    {
        return new Vector3(
            (cell.x * cellSize) + (cellSize * 0.5f),
            (cell.y * cellSize) + (cellSize * 0.5f),
            (cell.z * cellSize) + (cellSize * 0.5f)
        );
    }
}
