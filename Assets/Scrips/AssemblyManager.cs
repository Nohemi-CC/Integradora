using UnityEngine;

public class AssemblyManager : MonoBehaviour
{
    [Header("Orden esperado (de abajo hacia arriba)")]
    public IngredientItem.IngredientType[] expectedOrder = {
        IngredientItem.IngredientType.Bread,
        IngredientItem.IngredientType.Ham,
        IngredientItem.IngredientType.Cheese,
        IngredientItem.IngredientType.Tomato,
        IngredientItem.IngredientType.Lettuce,
        IngredientItem.IngredientType.Bread
    };

    [Header("UI de instrucciones")]
    public CookingInstructions cookingInstructions;

    int currentStep = 0;

    void Start()
    {
        // Mensaje inicial neutro + primera instrucción (SIN elogio)
        if (cookingInstructions != null)
        {
            cookingInstructions.SetTitle("Orden del sándwich");
            string intro = "¡Bien! Vamos a preparar un sándwich.";
            cookingInstructions.SetText($"{intro}\nColoca: {NombrePaso(0)}");
        }
    }

    public bool TryPlace(IngredientItem item)
    {
        if (item == null || item.placed) return false;
        if (currentStep >= expectedOrder.Length) return false;

        if (item.type == expectedOrder[currentStep])
        {
            // correcto
            item.placed = true;
            currentStep++;

            if (currentStep >= expectedOrder.Length)
            {
                // Sandwich terminado
                if (cookingInstructions != null)
                    cookingInstructions.SetText("🎉 ¡Listo! Has terminado tu sándwich. ¡Se ve delicioso! 😋");
            }
            else
            {
                // Elogio SOLO después del acierto
                if (cookingInstructions != null)
                    cookingInstructions.SetText($"✅ ¡Muy bien hecho! Ahora coloca: {NombrePaso(currentStep)}");
            }

            return true;
        }
        else
        {
            // Incorrecto
            if (cookingInstructions != null)
                cookingInstructions.SetText("⚠️ Ups… ese no era el ingrediente correcto. Intenta de nuevo 😊");
            return false;
        }
    }

    string NombrePaso(int idx)
    {
        var t = expectedOrder[Mathf.Clamp(idx, 0, expectedOrder.Length - 1)];
        switch (t)
        {
            case IngredientItem.IngredientType.Bread: return "Pan";
            case IngredientItem.IngredientType.Ham: return "Jamón";
            case IngredientItem.IngredientType.Cheese: return "Queso";
            case IngredientItem.IngredientType.Tomato: return "Jitomate";
            case IngredientItem.IngredientType.Lettuce: return "Lechuga";
        }
        return t.ToString();
    }
}
