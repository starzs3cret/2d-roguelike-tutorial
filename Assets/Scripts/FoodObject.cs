using UnityEngine;
public class FoodObject : CellObject
{
    public int FoodValue = 5;
    public int BigFoodValue = 15;

    public enum FoodType
    {
        Small,
        Big
    }
    public FoodType foodType = FoodType.Small;


    public override void PlayerEntered()
    {
        base.PlayerEntered();
        Destroy(gameObject); // Remove the food from the board when the player enters the cell
                             // Implement logic for when the player enters a cell with food

        if (IsDebug)
        {
            Debug.Log("Player has entered a cell with food! Food value: " + FoodValue + " Food type: " + foodType);
        }
        // You can add logic here to increase the player's food amount, etc.
        GameManager.Instance.UpdateFood(foodType == FoodType.Small ? FoodValue : BigFoodValue);
    }
}