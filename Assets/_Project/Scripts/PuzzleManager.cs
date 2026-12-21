using UnityEngine;
using UnityEngine.Events;
using System.Collections.Generic;

public class PuzzleManager : MonoBehaviour
{
    public static PuzzleManager Instance;

    public int totalPieces = 16;
    public UnityEvent onPuzzleComplete;

    private HashSet<SnapPieces> placed = new HashSet<SnapPieces>();

    void Awake()
    {
        Instance = this;
    }

    public void OnPieceSnapped(SnapPieces piece)
    {
        if (placed.Add(piece))
        {
            Debug.Log($"Pieces placed: {placed.Count}/{totalPieces}");

            if (placed.Count >= totalPieces)
                onPuzzleComplete?.Invoke();
        }
    }
}