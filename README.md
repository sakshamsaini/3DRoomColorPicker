# 3D Room Color Picker

A Unity project that allows users to select walls in a simple 3D room and change their color using a color picker. Designed to work on both **desktop and mobile platforms**.

---

## Features

- **Selectable Walls**: Click/tap on any wall to select it.  
- **Highlight on Selection**: Selected wall shows a visual highlight (semi-transparent overlay).  
- **Color Picker UI**: Adjust Red, Green, Blue sliders and preview the selected color.  
- **Apply Color**: Press **Apply** to change the wall’s color. After applying, the highlight is removed and the color panel hides.  
- **Camera Control**: Rotate the camera left/right around the room with mouse drag or one-finger touch. Camera does **not move when interacting with UI**.  
- **Mobile-Friendly**: Works on Android/iOS devices.  
- **Organized Assets**: All walls, highlight planes, and UI are structured for easy management.

---

## Setup Instructions

### Open Project in Unity

- Unity version: **2021.3 LTS or later** (or your Unity version used).  
- Open the `3DRoomColorPicker` project folder.

### Scene Setup

- Open `Room Scene.unity`.  
- Ensure each wall has a **child highlight plane** (semi-transparent, initially inactive).  
- Walls should have the **tag "Wall"**.

### UI Setup

- The Color Picker panel includes:
  - **Red, Green, Blue sliders**  
  - **Apply button**  
  - **Color preview image**  
- Assign the panel, sliders, button, and preview in the `WallColorPicker` script in the inspector.

### Camera Setup

- The main camera should have the `CameraControl` script attached.  
- Assign the **room center** (empty GameObject or capsule) as the `target`.

### Scripts

- `WallSelector.cs`: Handles wall selection and highlight.  
- `WallColorPicker.cs`: Handles color picking and applying colors.  
- `CameraControl.cs`: Handles left/right camera rotation, ignoring UI input.

---

## How to Use

1. Run the scene (desktop or mobile).  
2. Click/tap a wall → highlight appears, Color Picker UI shows.  
3. Adjust **RGB sliders** to preview the color.  
4. Press **Apply** → wall color changes, highlight removed, Color Picker hides.  
5. Click another wall → repeat the process.  
6. Drag mouse/finger **away from UI** to rotate camera left/right.

---

## Notes

- Ensure **all walls have a child highlight plane**.  
- Highlight planes must be **slightly larger than the wall** and **semi-transparent**.  
- UI clicks do not interfere with wall selection.  
- Dragging the camera does **not select walls**.

- ---

## License

This project is provided for educational/demo purposes. Modify and use freely.
