# SALVE-SE QUEM PUDER (Hole in the Wall)

A Unity-based "Hole in the Wall" style game that uses computer vision to track player poses. Players must physically match the shapes cut into moving walls to survive. The project uses Python (OpenCV/OpenPose) for pose detection and Unity for gameplay and rendering.

## 🎮 Gameplay
*   **Goal:** Survive as long as possible by fitting through holes in approaching walls.
*   **Controls:** Your body is the controller! Stand in front of your webcam and move your limbs to match the on-screen skeleton to the target shape.

## 🛠️ Architecture
The system consists of two main components communicating via UDP:

1.  **Unity Client:** Handles game logic, rendering, UI, and receives pose data.
2.  **Python Server:** Captures webcam footage, processes it using OpenPose (via OpenCV DNN), and streams joint coordinates and video feed to Unity.

**Communication Protocol:**
*   **UDP Port 5065:** JSON Pose Data (Keypoints).
*   **UDP Port 5066:** JPEG Video Feed (for debug/preview).
*   **HTTP Port 5000:** Flask server for runtime configuration updates from Unity to Python.

## 📋 Prerequisites

### Unity
*   **Unity Version:** 6000.3.2f1 (Unity 6)
*   **Render Pipeline:** Universal Render Pipeline (URP)

### Python Environment
*   Python 3.x
*   Required Libraries:
    ```bash
    pip install opencv-python numpy flask
    ```

### OpenPose Models
The Python script requires the COCO OpenPose Caffe models:
*   `pose_deploy_linevec.prototxt`
*   `pose_iter_440000.caffemodel`

## 📂 Project Structure
*   `Assets/Scenes/`: Game and Menu scenes.
*   `Assets/Scripts/API/`: Network communication (UDP receivers, Python launcher).
*   `Assets/Scripts/Bones/`: Skeleton mapping and collision logic.
*   `Assets/Python/`: Python scripts for computer vision.
*   `Assets/3D Models/`: Environment and wall assets.
*   `Assets/Shaders/`: Custom shaders for the "Hole in the Wall" effect.
