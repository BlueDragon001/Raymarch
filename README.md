# Raymarch Engine & Compute Shader Experiments

A high-performance Unity project focused on GPU-accelerated Raymarching, Fractal generation, and dynamic SDF (Signed Distance Field) manipulation using Compute Shaders and the Universal Render Pipeline (URP).

## Technical Overview

This project leverages the power of GPU compute kernels to render complex mathematical surfaces that are difficult or impossible to represent with traditional polygonal meshes. By utilizing Signed Distance Functions (SDFs), the engine can perform real-time raymarching for fractals, metaballs, and volumetric data.

### Key Features

#### 1. Compute Shader Raymarching (`RayMarching.compute`)
The core rendering logic is implemented in a HLSL Compute Shader, featuring:
- **Fractal Generation**: Optimized implementations of the **Mandelbulb** and **Mandelbox** fractals with adjustable power, scale, and iteration counts.
- **SDF Primitives**: Support for basic primitives like spheres, used for testing and blending.
- **Dynamic Lighting**: Real-time normal estimation using **central differences** (gradient estimation) for accurate diffuse lighting and surface shading.
- **Optimized Traversal**: Raymarching loop with distance-aided stepping and configurable hit thresholds for performance tuning.

#### 2. 3D Jump Flooding Algorithm (JFA)
Included in the compute shader is a **3D JFA implementation** (`JFA3D` kernel), which is a high-speed method for:
- Generating **Euclidean Distance Fields (EDF)** from seed voxels.
- Accelerating collision detection and volumetric effects.
- Multi-pass seed propagation for rapid distance calculation across 3D textures.

## Visual Showcase

### Mandelbulb & Mandelbox Demonstrations

| Mandelbulb | Mandelbox |
| :---: | :---: |
| ![Mandelbulb](Assets/gitAsset/mandlebulb.gif) | ![Mandelbox](Assets/gitAsset/mandlebox.gif) |

#### 3. Metaball System
A dynamic metaball management system that allows for real-time interaction between multiple field contributors:
- **MetaballManager**: A centralized CPU-side controller that handles culling, sorting, and data dispatching of metaball properties to global shader variables.
- **Field Contributors**: Individual components that define field strength, radius, and type (Polynomial, Gaussian, Exponential).


#### 4. URP Integration
The project integrates with the **Universal Render Pipeline** via a custom `ScriptableRendererFeature`. This allows raymarching effects to be:
- Injected into the URP Render Graph.
- Blitted onto the active color texture using `DrawProcedural`.
- Combined with standard mesh-based rendering for hybrid scenes.



## Implementation Details

### Raymarching Kernel
The `CSMain` kernel calculates the view ray in world space using the camera's inverse projection and camera-to-world matrices. It then performs the raymarching loop, stepping through the scene based on the distance returned by the `MandelbulbSDF` or other distance estimators.

### JFA Propagation
The JFA implementation uses power-of-two "jumps" to propagate seed information across a 3D volume, achieving $O(\log N)$ complexity for distance field generation where $N$ is the volume resolution.

## Project Structure

- **Assets/**: Main Unity assets directory.
    - **Assets/**: Nested assets folder containing scenes and scripts.
        - **Scenes/**: Project scenes, including the main `RayMarch.unity` scene.
        - **Script/**: All C# scripts and Compute Shaders.
    - **gitAsset/**: Media assets used for documentation and showcase (videos, images).
- **Packages/**: Unity package manifest and lock files.
- **ProjectSettings/**: Unity project configuration files.

## Getting Started
1. Ensure you are using a compatible version of Unity (Unity 2022.3+ recommended) with the **Universal Render Pipeline**.
2. Open the `RayMarch` scene in `Assets/Assets/Scenes/`.
3. Locate the `RayMarchHandler` in the hierarchy to adjust fractal parameters or SDF objects.
4. For Metaballs, use the `MetaballSceneSetup` script to quickly generate a test environment.

---
*Developed as a technical exploration into GPU-driven procedural rendering.*
