using UnityEngine; using UnityEngine.UI;
public class GearSystem: MonoBehaviour {
public CarController carController; public Button[] gearButtons; public Text gearText;
void Start() { UpdateGearUI(); for (int i = 0; i < gearButtons.Length; i++) { int index = i; gearButtons[i].onClick.AddListener(() => SelectGear(index));}}
void SelectGear(int gearIndex) { carController.ChangeGear(gearIndex); UpdateGearUI();}
void UpdateGearUI() { gearText.text = carController.currentGear.ToString(); for (int i = 0; i < gearButtons.Length; i++) { gearButtons[i].interactable = (i!= (int)carController.currentGear);}}
}