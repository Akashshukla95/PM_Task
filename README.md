# Light Spectrum Visualizer

## Assignment Report / Game Design Document (GDD)

---

## 1. Project Title

**Light Spectrum Visualizer: An Interactive Exploration of Wavelength and Energy**

---

## 2. Objective

The objective of this project is to create an interactive visual experience that helps users intuitively understand the relationship between **wavelength, energy, color, and intensity of light**. Instead of relying on text-heavy explanations, the project focuses on **gesture-driven interaction** and **real-time feedback** to promote experiential learning.

---

## 3. Concept Overview

The Light Spectrum Visualizer allows users to manipulate properties of light using natural gestures:

* Vertical dragging changes the **wavelength**, resulting in visible color shifts across the spectrum.
* A two-finger rotation gesture controls the **intensity (amplitude)** of light, affecting brightness, particle density, and sound volume.

The experience is designed to be exploratory rather than goal-oriented, encouraging users to learn through observation and interaction.

---

## 4. Learning Goals

The project aims to communicate the following scientific concepts:

* The visible light spectrum ranges approximately from 400 nm (violet) to 700 nm (red).
* Shorter wavelengths correspond to higher energy.
* Light intensity (amplitude) affects brightness but does not change color.
* Energy can be represented visually, spatially, and sonically.

---

## 5. Interaction Design

### 5.1 Vertical Drag – Wavelength Control

* **Input:** Single-finger vertical drag (or mouse drag in editor)
* **Effect:** Changes wavelength value
* **Visual Result:** Smooth color transitions from red to violet
* **Audio Result:** Pitch increases with higher energy (shorter wavelength)

This interaction allows users to directly explore how wavelength determines color and energy.

---

### 5.2 Two-Finger Rotate – Intensity Control

* **Input:** Two-finger rotation gesture
* **Effect:** Adjusts light intensity (amplitude)
* **Visual Result:** Increased brightness, glow, and particle emission
* **Audio Result:** Increased volume

This gesture reinforces the idea that intensity affects strength, not color.

---

## 6. Visual Design

### 6.1 Color System

* Colors are generated using HSV color space for smooth spectral transitions.
* Hue corresponds to wavelength, while brightness is influenced by intensity.

### 6.2 Particle System

Particles are used to visualize energy flow and field density.

Enhancements include:

* Additive blending for a light-emission feel
* Noise-based motion for organic movement
* Multiple particle layers (foreground, mid, background) to create depth
* Color fading over lifetime to represent energy dissipation

---

## 7. Audio Design

### 7.1 Sound Type

* Continuous ambient drone / pad sound
* No rhythm or melody to avoid distraction

### 7.2 Audio Mapping

* **Pitch:** Controlled by wavelength (higher energy → higher pitch)
* **Volume:** Controlled by intensity (higher amplitude → louder sound)

This creates a multisensory representation of light energy.

---

## 8. User Interface (UI)

### 8.1 Instructional Text

* Minimal on-screen instructions displayed at startup
* Text fades out after a few seconds to avoid distraction

### 8.2 Live Data Display

Live-updating values are shown to reinforce learning:

* Wavelength (nm)
* Intensity value
* Energy level (High / Medium / Low)

This explicitly connects user actions to scientific parameters.

---

## 9. Technical Implementation

* Engine: Unity
* Language: C#
* Input: Touch and mouse-based interaction
* Rendering: Particle systems with additive materials and post-processing bloom
* Audio: Unity AudioSource with real-time pitch and volume modulation

The system is modular, with separate controllers for input, visuals, particles, and audio.

---

## 10. User Experience Flow

1. User starts the application
2. Instruction text briefly explains gestures
3. User drags vertically to explore color changes
4. User rotates two fingers to adjust intensity
5. Visuals and sound respond immediately
6. User learns through observation and experimentation

---

## 11. Evaluation and Outcome

The project successfully demonstrates how abstract physical concepts can be communicated through interactive design. Users are able to understand wavelength, energy, and intensity relationships without prior theoretical knowledge.

---

## 12. Conclusion

The Light Spectrum Visualizer transforms scientific concepts into an intuitive, immersive experience. By combining gesture-based interaction, real-time visuals, and sound, the project emphasizes experiential learning and demonstrates how interactive media can enhance educational clarity.

---

**End of Report**
