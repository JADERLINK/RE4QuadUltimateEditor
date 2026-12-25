using System;
using OpenTK.Mathematics;

namespace NsCamera
// basedo em https://github.com/DavidSM64/Quad64/blob/master/src/Viewer/Camera.cs
// e em https://github.com/opentk/LearnOpenTK/blob/master/Common/Camera.cs
{

    public class Camera
    {
        public enum CameraMode : int
        {
            FLY = 0,
            ORBIT = 1,
            LOOK_DIRECTION = 2
        }

        public enum LookDirection : int
        {
            TOP = 0,
            BOTTOM = 1,
            LEFT = 2,
            RIGHT = 3,
            FRONT = 4,
            BACK = 5
        }

        private readonly Vector3[] lookPositions =
        [
            new Vector3(0, 1640, 0), // top
            new Vector3(0, -1640, 0), // bottom
            new Vector3(-1640, 0, 0), // left
            new Vector3(1640, 0, 0), // right
            new Vector3(0, 0, 1640), // front
            new Vector3(0, 0, -1640)  // back
        ];

        private readonly Vector2[] lookEye = // _pitch, _yaw, in degrees
        [
            new Vector2(-90, -89.99999f), // top
            new Vector2(90, 89.99999f), // bottom
            new Vector2(0, 0), // left
            new Vector2(180, 0), // right
            new Vector2(-90, 0), // front
            new Vector2(90, 0)  // back
        ];

        private float mouseSensitivityMultiplier = 1.0f;
        public float MouseSensitivityMultiplier { get { return mouseSensitivityMultiplier; } set { mouseSensitivityMultiplier = value; } }

        private float camSpeedMultiplier = 1.0f;
        public float CamSpeedMultiplier { get { return camSpeedMultiplier; } set { camSpeedMultiplier = value; } }

        private readonly Vector3 FixedUp = new Vector3(0, 1, 0);

        private CameraMode camMode = CameraMode.FLY;
        private LookDirection currentLookDirection;

        public CameraMode CamMode { get { return camMode; } }
        public LookDirection CurrentLookDirection { get { return currentLookDirection; } }

        private Vector3 pos = Vector3.Zero;
        private Vector3 lookat = Vector3.Zero;

        private Vector3 savedCamPos = Vector3.Zero;

        public Vector3 Position { get { return pos; } set { pos = value; } } // posição da camera, para ambos os modos
        public Vector3 LookAt { get { return lookat; } set { lookat = value; } } // usado no Quad, modo ORBIT

        // Those vectors are directions pointing outwards from the camera to define how it rotated
        private Vector3 _front = -Vector3.UnitZ; //front back
        private Vector3 _up = Vector3.UnitY; // up down
        private Vector3 _right = Vector3.UnitX; // right left

        public Vector3 Front => _front;
        public Vector3 Up => _up;
        public Vector3 Right => _right;

        /// <summary>
        /// Rotation around the X axis (radians) // CamAngleY
        /// </summary>
        private float _pitch;
        /// <summary>
        /// Rotation around the Y axis (radians) // CamAngleX
        /// </summary>
        private float _yaw = -MathHelper.PiOver2; // Without this you would be started rotated 90 degrees right

        /// <summary>
        /// Rotation around the Y axis (radians) // CamAngleX
        /// </summary>
        public float Yaw { get { return _yaw; } }
        /// <summary>
        /// Rotation around the X axis (radians) // CamAngleY
        /// </summary>
        public float Pitch { get { return _pitch; } }


        // We convert from degrees to radians as soon as the property is set to improve performance
        public float PitchDegrees
        {
            get => MathHelper.RadiansToDegrees(_pitch);
            set
            {
                // We clamp the pitch value between -89 and 89 to prevent the camera from going upside down, and a bunch
                // of weird "bugs" when you are using euler angles for rotation.
                // If you want to read more about this you can try researching a topic called gimbal lock
                var angle = MathHelper.Clamp(value, -89f, 89f);
                _pitch = MathHelper.DegreesToRadians(angle);
                UpdateVectors();
            }
        }

        // We convert from degrees to radians as soon as the property is set to improve performance
        public float YawDegrees
        {
            get => MathHelper.RadiansToDegrees(_yaw);
            set
            {
                float newVal = value;
                if (value > 0)
                {
                    while (newVal > 360)
                    {
                        newVal -= 360;
                    }
                }
                else if (newVal < 0)
                {
                    while (newVal < -360)
                    {
                        newVal += 360;
                    }
                }

                _yaw = MathHelper.DegreesToRadians(newVal);
                UpdateVectors();
            }
        }

        private bool resetMouse = true;
        private float lastMouseX = -1, lastMouseY = -1;

        public void resetMouseStuff()
        {
            resetMouse = true;
        }

        public void resetMouseStuff(float mouseX, float mouseY)
        {
            lastMouseX = mouseX;
            lastMouseY = mouseY;
            resetMouse = true;
        }

        private float orbitDistance = 500.0f;
        private float orbitTheta = 0.0f, orbitPhi = 0.0f;

        public bool IsOrbitCamera()
        {
            return camMode == CameraMode.ORBIT;
        }


        //-------
        // to be used in moving the object
        private Vector3 moveObj_front = -Vector3.UnitZ; //front back
        private Vector3 moveObj_right = Vector3.UnitX; // right left

        public Vector3 MoveObjFront => moveObj_front;
        public Vector3 MoveObjRight => moveObj_right;
        //-------

        public Camera()
        {
            UpdateVectors();
            OrientateCam();
            resetMouse = true;
        }

        public void ResetCameraToZero()
        {
            camMode = CameraMode.FLY;
            pos = Vector3.Zero;
            _pitch = 0;
            _yaw = -MathHelper.PiOver2;
            UpdateVectors();
            OrientateCam();
            resetMouse = true;
        }

        public void ResetAndMoveCameraToSelectedObj() 
        {
            camMode = CameraMode.FLY;
            pos = Vector3.Zero;
            _pitch = 0;
            _yaw = -MathHelper.PiOver2;
            orbitTheta = -getSelectedObjectNode?.Invoke()?.GetObjAngleY_ToCamera(getSelectedSubObjType?.Invoke() ?? 0) ?? 0;
            orbitPhi = -0.60f;
            orbitDistance = 2.6f;
            updateOrbitCameraAnyMode();
            OrientateCam();
            resetMouse = true;
        }

        public void SetToFlyMode()
        {
            camMode = CameraMode.FLY;
            UpdateVectors();
            OrientateCam();
            resetMouse = true;
        }

        public void SetToOrbitMode()
        {
            camMode = CameraMode.ORBIT;
            ResetOrbitToSelectedObject();
            updateOrbitCamera();
            UpdateVectors();
            resetMouse = true;
        }

        public void SetCameraMode_LookDirection(LookDirection dir)
        {
            camMode = CameraMode.LOOK_DIRECTION;
            currentLookDirection = dir;
            pos = lookPositions[(int)dir];
            _yaw = MathHelper.DegreesToRadians(lookEye[(int)dir].X);
            _pitch = MathHelper.DegreesToRadians(lookEye[(int)dir].Y);
            OrientateCam();
            UpdateVectors();
            resetMouse = true;
        }


        public Matrix4 GetViewMatrix()
        {
            if (camMode == CameraMode.ORBIT && getSelectedObjectNode != null && getSelectedObjectNode() != null)
            {
                return Matrix4.LookAt(pos, lookat, FixedUp);
            }
            return Matrix4.LookAt(pos, pos + _front, _up);
        }


        private void UpdateAnglesFromOrbit()
        {
            Vector3 direction = Vector3.Normalize((lookat - pos) / 100f);
            _yaw = (float)Math.Atan2(direction.Z, direction.X);
            _pitch = (float)Math.Asin(direction.Y);
            UpdateVectors();
        }


        // This function is going to update the direction vertices using some of the math learned in the web tutorials
        private void UpdateVectors()
        {
            // First the front matrix is calculated using some basic trigonometry
            _front.X = (float)Math.Cos(_pitch) * (float)Math.Cos(_yaw);
            _front.Y = (float)Math.Sin(_pitch);
            _front.Z = (float)Math.Cos(_pitch) * (float)Math.Sin(_yaw);

            // We need to make sure the vectors are all normalized, as otherwise we would get some funky results
            _front = Vector3.Normalize(_front);

            // Calculate both the right and the up vector using cross product
            // Note that we are calculating the right from the global up, this behaviour might
            // not be what you need for all cameras so keep this in mind if you do not want a FPS camera
            _right = Vector3.Normalize(Vector3.Cross(_front, Vector3.UnitY));
            _up = Vector3.Normalize(Vector3.Cross(_right, _front));

            // para ser usado na movimentação dos objetos
            moveObj_front.X = (float)Math.Cos(_yaw);
            moveObj_front.Y = 0;
            moveObj_front.Z = (float)Math.Sin(_yaw);
            moveObj_front = Vector3.Normalize(moveObj_front);
            moveObj_right = Vector3.Normalize(Vector3.Cross(_front, Vector3.UnitY));
        }

        private void OrientateCam()
        {
            float CamLX = (float)Math.Cos(_pitch) * (float)Math.Cos(_yaw);
            float CamLY = (float)Math.Sin(_pitch);
            float CamLZ = (float)Math.Cos(_pitch) * (float)Math.Sin(_yaw);
            lookat.X = (pos.X + CamLX) * 100f;
            lookat.Y = (pos.Y + CamLY) * 100f;
            lookat.Z = (pos.Z + CamLZ) * 100f;
        }

        public void updateCameraToUp(float deltaTime)
        {
            pos += _up * (camSpeedMultiplier * 225) * deltaTime; // Up
        }

        public void updateCameraToDown(float deltaTime)
        {
            pos -= _up * (camSpeedMultiplier * 225) * deltaTime; // Down
        }

        public void updateCameraToRight(float deltaTime)
        {
            pos += _right * (camSpeedMultiplier * 225) * deltaTime; // Right
        }

        public void updateCameraToLeft(float deltaTime)
        {
            pos -= _right * (camSpeedMultiplier * 225) * deltaTime; // Left
        }

        public void updateCameraToFront(float deltaTime)
        {
            pos += _front * (camSpeedMultiplier * 225) * deltaTime; // Forward 
        }

        public void updateCameraToBack(float deltaTime)
        {
            pos -= _front * (camSpeedMultiplier * 225) * deltaTime; // Backwards
        }

        public void updateCameraOffsetMatrixWithMouse(bool isControlDown, float mouseX, float mouseY, bool invert = false)
        {
            if (camMode == CameraMode.ORBIT && getSelectedObjectNode != null && getSelectedObjectNode() != null)
            {
                updateCameraOffsetWithMouse_ORBIT(mouseX, mouseY, invert);
            }
            else if (camMode == CameraMode.LOOK_DIRECTION || isControlDown)
            {
                updateCameraOffsetWithMouse_LOOK(mouseX, mouseY, invert, isControlDown);
            }
            else
            {
                updateCameraMatrixWithMouse_FLY(mouseX, mouseY, invert);
            }
        }

        private void updateCameraMatrixWithMouse_FLY(float mouseX, float mouseY, bool invert)
        {
            if (resetMouse)
            {
                lastMouseX = mouseX;
                lastMouseY = mouseY;
                resetMouse = false;
            }
            else
            {
                float deltaX = mouseX - lastMouseX;
                float deltaY = mouseY - lastMouseY;
                lastMouseX = mouseX;
                lastMouseY = mouseY;

                if (invert)
                {
                    deltaX = -deltaX;
                    deltaY = -deltaY;
                }

                float sensitivity = 0.2f * mouseSensitivityMultiplier;
                //Apply the camera pitch and yaw (we clamp the pitch in the camera class)
                YawDegrees += deltaX * sensitivity;
                PitchDegrees -= deltaY * sensitivity; // reversed since y-coordinates range from bottom to top
            }

        }

        private void updateCameraOffsetWithMouse_LOOK(float mouseX, float mouseY, bool invert, bool isControlDown)
        {
            if (resetMouse)
            {
                savedCamPos = pos; // aqui tem que ser atualizado pois é usado aqui.
                lastMouseX = mouseX;
                lastMouseY = mouseY;
                resetMouse = false;
            }
            float deltaX = (-mouseX) + lastMouseX;
            float deltaY = (-mouseY) + lastMouseY;

            float controlDownExtraSpeed = 1f;
            if (camMode == CameraMode.LOOK_DIRECTION && !isControlDown)
            {
                controlDownExtraSpeed = 3f;
            }

            if (invert)
            {
                deltaX = -deltaX;
                deltaY = -deltaY;
            }

            float sensitivity = 2.2f * controlDownExtraSpeed * camSpeedMultiplier;
            pos = savedCamPos + (-_right * (deltaX) * sensitivity) + (_up * (deltaY) * sensitivity);
        }

        private void updateCameraOffsetWithMouse_ORBIT(float mouseX, float mouseY, bool invert)
        {
            if (resetMouse)
            {
                lastMouseX = mouseX;
                lastMouseY = mouseY;
                resetMouse = false;
            }
            float deltaX = (-mouseX) + lastMouseX;
            float deltaY = (-mouseY) + lastMouseY;
            lastMouseX = mouseX;
            lastMouseY = mouseY;
            if (invert)
            {
                deltaX = -deltaX;
                deltaY = -deltaY;
            }
            orbitTheta += deltaX * 0.01f * mouseSensitivityMultiplier;
            orbitPhi -= deltaY * 0.01f * mouseSensitivityMultiplier;
            orbitPhi = MathHelper.Clamp(orbitPhi, -1.57f, 1.57f);
            updateOrbitCamera();
        }

        public void updateCameraMatrixWithScrollWheel(int amt, bool isControlDown, bool invert = false)
        {
            if (invert)
            {
                amt = -amt;
            }
            if (camMode == CameraMode.ORBIT && getSelectedObjectNode != null && getSelectedObjectNode() != null)
            {
                updateCameraMatrixWithScrollWheel_ORBIT(amt, isControlDown);
            }
            else
            {
                updateCameraMatrixWithScrollWheel_FLY(amt, isControlDown);
            }
        }

        private void updateCameraMatrixWithScrollWheel_FLY(int amt, bool isControlDown)
        {
            float controlDownExtraSpeed = 1f;
            if ((camMode == CameraMode.LOOK_DIRECTION && !isControlDown) || (isControlDown && camMode != CameraMode.LOOK_DIRECTION))
            {
                controlDownExtraSpeed = 3f;
            }
            pos += _front * amt * camSpeedMultiplier * controlDownExtraSpeed;
        }

        private void updateCameraMatrixWithScrollWheel_ORBIT(int amt, bool isControlDown)
        {
            float controlDownExtraSpeed = 1f;
            if (isControlDown)
            {
                controlDownExtraSpeed = 3f;
            }
            orbitDistance -= amt * 0.5f * camSpeedMultiplier * controlDownExtraSpeed;
            if (orbitDistance < 10.0f)
            { orbitDistance = 10.0f; }
            updateOrbitCamera();
        }

        public Func<IObjectNode> getSelectedObjectNode = null;
        public Func<byte> getSelectedSubObjType = null;

        public float SelectedObjPosY()
        {
            IObjectNode obj = getSelectedObjectNode?.Invoke();
            if (obj == null) { return 0; }

            return obj.GetObjPosition_ToCamera(getSelectedSubObjType?.Invoke() ?? 0).Y;
        }

        private void updateOrbitCamera()
        {
            if (camMode == CameraMode.ORBIT)
            {
                updateOrbitCameraAnyMode();
            }
        }

        private void updateOrbitCameraAnyMode() 
        {
            IObjectNode obj = getSelectedObjectNode?.Invoke();
            if (obj == null) { return; }

            Vector3 objPos = obj.GetObjPosition_ToCamera(getSelectedSubObjType?.Invoke() ?? 0);
            pos.X = objPos.X + (float)(Math.Cos(orbitPhi) * -Math.Sin(orbitTheta) * orbitDistance);
            pos.Y = objPos.Y + (float)(-Math.Sin(orbitPhi) * orbitDistance);
            pos.Z = objPos.Z + (float)(Math.Cos(orbitPhi) * Math.Cos(orbitTheta) * orbitDistance);
            lookat.X = objPos.X;
            lookat.Y = objPos.Y;
            lookat.Z = objPos.Z;
            UpdateAnglesFromOrbit();
        }

        public void ResetOrbitToSelectedObject()
        {
            IObjectNode obj = getSelectedObjectNode?.Invoke();
            if (obj == null) { return; }

            orbitTheta = -obj.GetObjAngleY_ToCamera(getSelectedSubObjType?.Invoke() ?? 0);
            orbitPhi = -0.30f;
            orbitDistance = 100.0f;
        }

        public void UpdateCameraOrbitOnChangeValue()
        {
            if (camMode == CameraMode.ORBIT && getSelectedObjectNode != null && getSelectedObjectNode() != null)
            {
                updateOrbitCamera();
                UpdateVectors();
                resetMouse = true;
            }
        }

    }

    public interface IObjectNode
    {
        Vector3 GetObjPosition_ToCamera(byte SubObjType);
        float GetObjAngleY_ToCamera( byte SubObjType);
    }

}
