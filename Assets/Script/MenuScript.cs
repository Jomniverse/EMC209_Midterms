using System;
using UnityEngine;

public class MenuScript : MonoBehaviour
{
    [Header("Controller Input")]
    public Vector2 analogInput;

    [SerializeField]
    private float stickDeadZone = 0.25f;

    [Header("Selection")]
    public float currentAngle;
    public int selection;

    [SerializeField]
    private float angleOffset = 150f;

    [Header("Menu Items")]
    [SerializeField]
    private GameObject[] menuItems;

    [Header("HUD Mask Sprite Indexes")]
    [Tooltip(
        "Each element matches Menu Items. " +
        "The value is the matching sprite index."
    )]
    [SerializeField]
    private int[] maskSpriteIndexes;

    public event Action<int> MaskSelected;

    private bool wheelEnabled;
    private int previousSelection = -1;

    private MenuItem_Script currentMenuItem;
    private MenuItem_Script previousMenuItem;

    public void SetWheelEnabled(bool value)
    {
        wheelEnabled = value;
        analogInput = Vector2.zero;

        if (!wheelEnabled)
        {
            DeselectCurrentItem();
        }
    }

    public void SetWheelInput(Vector2 input)
    {
        if (!wheelEnabled)
        {
            return;
        }

        analogInput = input;
    }

    private void Update()
    {
        if (!wheelEnabled)
        {
            return;
        }

        if (menuItems == null ||
            menuItems.Length == 0)
        {
            return;
        }

        if (analogInput.magnitude <
            stickDeadZone)
        {
            return;
        }

        currentAngle = Mathf.Atan2(
            analogInput.y,
            analogInput.x
        ) * Mathf.Rad2Deg;

        currentAngle =
            (currentAngle + 360f) % 360f;

        float anglePerItem =
            360f / menuItems.Length;

        float adjustedAngle =
            (
                currentAngle -
                angleOffset +
                360f
            ) % 360f;

        selection = Mathf.FloorToInt(
            adjustedAngle / anglePerItem
        );

        selection = Mathf.Clamp(
            selection,
            0,
            menuItems.Length - 1
        );

        if (selection == previousSelection)
        {
            return;
        }

        ChangeSelection(selection);
    }

    private void ChangeSelection(int newSelection)
    {
        DeselectPreviousItem();

        previousSelection = newSelection;

        GameObject selectedItem =
            menuItems[previousSelection];

        if (selectedItem != null)
        {
            currentMenuItem =
                selectedItem
                .GetComponent<MenuItem_Script>();

            if (currentMenuItem != null)
            {
                currentMenuItem.Select();
            }
        }

        int maskSpriteIndex =
            GetMaskSpriteIndex(previousSelection);

        MaskSelected?.Invoke(maskSpriteIndex);
    }

    private int GetMaskSpriteIndex(
        int menuItemIndex)
    {
        if (maskSpriteIndexes == null ||
            maskSpriteIndexes.Length == 0)
        {
            return menuItemIndex;
        }

        if (menuItemIndex < 0 ||
            menuItemIndex >=
            maskSpriteIndexes.Length)
        {
            return menuItemIndex;
        }

        return maskSpriteIndexes[menuItemIndex];
    }

    private void DeselectPreviousItem()
    {
        if (menuItems == null)
        {
            return;
        }

        if (previousSelection < 0 ||
            previousSelection >= menuItems.Length)
        {
            return;
        }

        GameObject previousItem =
            menuItems[previousSelection];

        if (previousItem == null)
        {
            return;
        }

        previousMenuItem =
            previousItem
            .GetComponent<MenuItem_Script>();

        if (previousMenuItem != null)
        {
            previousMenuItem.Deselect();
        }
    }

    private void DeselectCurrentItem()
    {
        DeselectPreviousItem();

        previousSelection = -1;
        currentMenuItem = null;
        previousMenuItem = null;
    }
}