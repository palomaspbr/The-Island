using System;
using System.Text;
using UnityEngine;
using UnityEngine.Tilemaps;

/// <summary>Joins the three fragments of level 4 into a Micro QR code (size M3) and reads its text.</summary>
public static class MicroQrReader
{
    private const int Size = 15, FormatMask = 0x4445, SymbolM3Low = 3, SymbolM3Medium = 4;

    // Where the top left corner of each fragment is in the room.
    private static readonly Vector2Int TopRight = new Vector2Int(54, 10), BottomLeft = new Vector2Int(-70, 4), BottomRight = new Vector2Int(9, -1);

    public static string Read(Tilemap map)
    {
        bool[,] code = new bool[Size, Size];
        Copy(map, TopRight, code, 0, 8, 8, 7);
        Copy(map, BottomLeft, code, 8, 0, 7, 7);
        Copy(map, BottomRight, code, 8, 7, 7, 8);

        int format = 0;
        for (int column = 1; column <= 8; column++) format = format << 1 | (code[8, column] ? 1 : 0);
        for (int row = 7; row >= 1; row--) format = format << 1 | (code[row, 8] ? 1 : 0);
        format ^= FormatMask;
        if (format >> 12 != SymbolM3Low && format >> 12 != SymbolM3Medium) throw new FormatException("Not an M3 code.");

        string bits = ReadBits(code, format >> 10 & 3);
        if (bits.Substring(0, 2) != "10") throw new FormatException("Not a text.");
        int letters = Convert.ToInt32(bits.Substring(2, 4), 2);
        StringBuilder text = new StringBuilder();
        for (int i = 0; i < letters; i++) text.Append((char)Convert.ToInt32(bits.Substring(6 + i * 8, 8), 2));
        return text.ToString();
    }

    private static void Copy(Tilemap map, Vector2Int corner, bool[,] code, int firstRow, int firstColumn, int rows, int columns)
    {
        for (int row = 0; row < rows; row++)
            for (int column = 0; column < columns; column++)
                code[firstRow + row, firstColumn + column] = map.HasTile(new Vector3Int(corner.x + column, corner.y - row, 0));
    }

    private static string ReadBits(bool[,] code, int mask)
    {
        StringBuilder bits = new StringBuilder();
        bool isGoingUp = true;
        for (int right = Size - 1; right > 0; right -= 2, isGoingUp = !isGoingUp)
            for (int step = 0; step < Size; step++)
            {
                int row = isGoingUp ? Size - 1 - step : step;
                for (int column = right; column > right - 2; column--)
                {
                    bool isPattern = row == 0 || column == 0 || row <= 8 && column <= 8;
                    if (!isPattern) bits.Append(code[row, column] ^ IsFlipped(mask, row, column) ? '1' : '0');
                }
            }
        return bits.ToString();
    }

    private static bool IsFlipped(int mask, int row, int column)
    {
        switch (mask)
        {
            case 0: return row % 2 == 0;
            case 1: return (row / 2 + column / 3) % 2 == 0;
            case 2: return (row * column % 2 + row * column % 3) % 2 == 0;
            default: return ((row + column) % 2 + row * column % 3) % 2 == 0;
        }
    }
}
