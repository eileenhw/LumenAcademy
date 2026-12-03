
using UnityEngine;

public class PuzzleManager : MonoBehaviour
{
    [Header("Puzzle Settings")]
    public BoxCollider2D puzzleBox;
    public ObjectDrag[] puzzleObjects;

    [Header("UI Settings")]
    public CompletedPanelController completedPanelController;

    private bool puzzleCompleted = false;

    // Check whether the object's actual polygon shape
    // is completely inside the puzzle box
    public bool IsInsideBox(ObjectDrag item)
    {
        if (item == null || puzzleBox == null)
        {
            return false;
        }

        PolygonCollider2D itemCollider =
            item.GetComponent<PolygonCollider2D>();

        if (itemCollider == null)
        {
            Debug.LogWarning(
                item.name + " does not have a Polygon Collider 2D."
            );

            return false;
        }

        // Check every vertex of every polygon path
        for (int pathIndex = 0;
             pathIndex < itemCollider.pathCount;
             pathIndex++)
        {
            Vector2[] points =
                itemCollider.GetPath(pathIndex);

            foreach (Vector2 point in points)
            {
                // Convert the collider's local point
                // into world position
                Vector2 localPoint =
                    point + itemCollider.offset;

                Vector2 worldPoint =
                    itemCollider.transform.TransformPoint(
                        localPoint
                    );

                // Check whether this actual collider point
                // is inside the puzzle box
                if (!puzzleBox.OverlapPoint(worldPoint))
                {
                    Debug.Log(
                        item.name +
                        " collider point outside box: " +
                        worldPoint
                    );

                    return false;
                }
            }
        }

        return true;
    }

    // Check whether two objects overlap
    public bool IsOverlapping(
        ObjectDrag itemA,
        ObjectDrag itemB)
    {
        if (itemA == null || itemB == null)
        {
            return false;
        }

        Collider2D colliderA =
            itemA.GetComponent<Collider2D>();

        Collider2D colliderB =
            itemB.GetComponent<Collider2D>();

        if (colliderA == null || colliderB == null)
        {
            return false;
        }

        return colliderA.Distance(colliderB).isOverlapped;
    }

    // Check object placement after dragging
    public void CheckObjectPlacement(ObjectDrag item)
    {
        if (item == null || item.IsLocked)
        {
            return;
        }

        Physics2D.SyncTransforms();

        // Check whether the object is inside the puzzle box
        if (!IsInsideBox(item))
        {
            item.ResetPosition();

            Debug.Log(
                "Object returned: Outside the box."
            );

            return;
        }

        // Check whether the object overlaps
        // with another object
        foreach (ObjectDrag other in puzzleObjects)
        {
            if (other == null || other == item)
            {
                continue;
            }

            if (IsOverlapping(item, other))
            {
                item.ResetPosition();

                Debug.Log(
                    "Object returned: Overlapping."
                );

                return;
            }
        }

        // Try to snap the object to its target
        // position and rotation
        if (item.TrySnapToTarget())
        {
            Physics2D.SyncTransforms();

            Debug.Log(
                item.name + " snapped and locked!"
            );

            CheckPuzzleCompletion();
        }
        else
        {
            Debug.Log(
                "Object placed, but not in the correct position."
            );
        }
    }

    // Check whether all puzzle objects are locked
    private void CheckPuzzleCompletion()
    {
        if (puzzleCompleted)
        {
            return;
        }

        foreach (ObjectDrag item in puzzleObjects)
        {
            if (item == null || !item.IsLocked)
            {
                return;
            }
        }

        puzzleCompleted = true;

        Debug.Log("Puzzle Completed!");

        // Show the Completed panel
        if (completedPanelController != null)
        {
            completedPanelController.ShowCompleted();
        }
        else
        {
            Debug.LogWarning(
                "CompletedPanelController is not assigned!"
            );
        }
    }
}
