using UnityEngine;


// 1.11 = 200 cm
// 1.10 = 198 cm
// 1.09 = 196 cm
// 1.08 = 194 cm
// 1.07 = 193 cm
// 1.06 = 191 cm
// 1.05 = 189 cm
// 1.04 = 187 cm
// 1.03 = 185 cm
// 1.02 = 184 cm
// 1.01 = 182 cm
// 1.00 = 180 cm
// 0.99 = 178 cm
// 0.98 = 176 cm
// 0.97 = 175 cm
// 0.96 = 173 cm
// 0.95 = 171 cm
// 0.94 = 169 cm
// 0.93 = 167 cm
// 0.92 = 166 cm
// 0.91 = 164 cm
// 0.90 = 162 cm
// 0.89 = 160 cm


[RequireComponent(typeof(Equipment))]
public class AgentBodySize : MonoBehaviour
{
    public int ResultHeight = 0;

    // Рост в сотых долях: 100 = 180 см
    private const int MinStep = 89;        // 160 см
    private const int CommonMaxStep = 96;  // 173 см, до сюда все равновероятны
    private const int MaxStep = 111;       // 200 см
    private const float TallDecay = 0.75f; // чем меньше, тем реже высокие

    private void Awake()
    {
        float height = RollHeight();
        float build = Random.Range(0.96f, 1.04f); // ширина относительно роста

        // Низкий: плохие гены роста, есть шанс быть ещё ниже
        if (height <= 0.92f && Random.value < 0.2f) height -= Random.Range(0.01f, 0.04f);

        float width = height * build;
        transform.localScale = new Vector3(width, height, width);

        // Возвращаем оружию и щиту исходный размер
        float compensation = 1f / (height * Mathf.Sqrt(build));

        Equipment equipment = GetComponent<Equipment>();
        equipment.RIGHT_HAND_COMBAT.localScale *= compensation;
        equipment.LEFT_HAND_COMBAT.localScale *= compensation;

        ResultHeight = (int)(180 * height);
    }

    private static float RollHeight()
    {
        float total = 0f;
        for (int step = MinStep; step <= MaxStep; step++) total += Weight(step);

        float roll = Random.value * total;

        for (int step = MinStep; step <= MaxStep; step++)
        {
            roll -= Weight(step);
            if (roll <= 0f) return step / 100f;
        }

        return MaxStep / 100f;
    }

    private static float Weight(int step) => step <= CommonMaxStep ? 1f : Mathf.Pow(TallDecay, step - CommonMaxStep);
}