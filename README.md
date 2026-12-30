# Gray-Scott Diffusion Demonstration

[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](./LICENSE)
![Maintainer](https://img.shields.io/badge/maintainer-caetanoag-blue)

An interactive implementation of the [Gray-Scott reaction-diffusion model](https://groups.csail.mit.edu/mac/projects/amorphous/GrayScott/), developed in C# using Raylib.

The application demonstrates how complex organic patterns emerge from simple mathematical rules governing the reaction and diffusion of two chemical substances.
## Demonstration

<p align="center">
  <img src="./assets/demonstration.gif"
       alt="Gray-Scott Mitosis Demonstration"
       width="576">
</p>

## Features

- **Texture-Based Rendering:** Renders the entire simulation grid as a single textured quadrilateral, reducing geometry submission overhead.
- **Double Buffering:** Preserves the previous simulation state throughout each numerical iteration.
- **Pattern Presets:** Includes mitosis, coral growth, labyrinths, worms and chaotic spots.
- **Interactive Chemical Injection:** Introduce chemical B into the simulation using the mouse.
- **Color Palettes:** Switch between different color combinations in real time.
- **Rendering Modes:** Supports binary thresholding and gradient-based color interpolation.
- **Periodic Boundary Conditions:** Allows chemical concentrations to propagate across opposite grid boundaries.
- **Reproducible Initial Conditions:** Supports deterministic, configurable chemical seeding.

## Mathematical Model

The simulation is governed by two coupled partial differential equations describing the concentrations of chemicals A and B.

The equations are approximated using explicit Euler integration and a discrete Laplacian convolution kernel.

Different combinations of feed and kill rates produce distinct emergent behaviors, including self-replicating spots and branching structures.

## Controls

| Input | Action |
|---|---|
| Left Mouse Button | Inject chemical B |
| R | Reset simulation |
| Left / Right Arrow | Change pattern preset |
| G | Toggle rendering mode |
| C | Change color palette |

## Running Locally

Install the .NET SDK, then run the following commands from the project directory:

```bash
dotnet restore
dotnet run -c Release
```

## Technologies

- C#
- .NET
- Raylib-cs
- Michroma

## References

- [Gray-Scott Model of Reaction Diffusion, MIT](https://groups.csail.mit.edu/mac/projects/amorphous/GrayScott/)
- [Complex Patterns in a Simple System, John E. Pearson (1993)](https://doi.org/10.1126/science.261.5118.189)
- [Reaction-Diffusion Tutorial, Karl Sims](https://www.karlsims.com/rd.html)
- [Extended Gray-Scott Pattern Classification, Robert Munafo](https://mrob.com/pub/comp/xmorphia/pearson-classes.html)

## License

The application is distributed under the [MIT License](./LICENSE). The Michroma font is distributed under the SIL Open Font License.