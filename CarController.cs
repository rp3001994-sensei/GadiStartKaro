using UnityEngine;
public class CarController: MonoBehaviour {
public float maxSpeed = 30f;
public float acceleration = 10f;
public float turnSpeed = 100f;
private float currentSpeed = 0f;
private bool isAccelerating = false;
private bool isBraking = false;
public enum Gear { P, N, R, D}
public Gear currentGear = Gear.P;
void Update() {
if (isAccelerating && currentGear == Gear.D) currentSpeed += acceleration * Time.deltaTime;
else if (isBraking && currentGear == Gear.R) currentSpeed -= acceleration * Time.deltaTime;
else currentSpeed = Mathf.Lerp(currentSpeed, 0, 2f * Time.deltaTime);
currentSpeed = Mathf.Clamp(currentSpeed, -maxSpeed/2, maxSpeed);
transform.position += transform.forward * currentSpeed * Time.deltaTime;
}
public void Accelerate(bool pressed) { isAccelerating = pressed;}
public void Brake(bool pressed) { isBraking = pressed;}
public void ChangeGear(int gearIndex) { currentGear = (Gear)gearIndex; if (currentGear == Gear.P || currentGear == Gear.N) currentSpeed = 0;}
}