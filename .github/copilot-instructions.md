# GitHub Copilot Instructions for Move Interaction Cell Mod

## Mod Overview and Purpose

The **Move Interaction Cell** mod for RimWorld allows players to rotate and move the interaction spot of buildings. This mod enhances gameplay by providing greater flexibility in arranging and utilizing workbenches and other structures in the kitchen and other areas of the colony. Players can rotate the interaction spot by clicking on it, rotate in the opposite direction by holding down the Shift key, and reset the interaction spot by right-clicking.

## Key Features and Systems

### Core Features

- **Rotate Interaction Spot**: Users can rotate the interaction spot of buildings by clicking on them.
- **Reverse Rotation**: By holding down the Shift key, users can rotate the interaction spot in the opposite direction.
- **Reset Interaction Spot**: Right-clicking on the interaction spot resets it to its default position.

### Key Systems

- **GameComponent_InteractionCellTracker**: This component tracks and manages the interaction spots of buildings throughout the game.
- **Designator_Install_SelectedUpdate**: This designator is used to update the selected building's interaction spot.
- **Thing_Destroy**: This class handles the destruction of buildings, ensuring that their interaction spots are properly reset.
- **Building_GetGizmos**: This class is responsible for providing the interaction cell gizmos that players can use to manipulate the interaction spots.
- **ReferenceEqualityComparer**: A custom equality comparer used for reference types to ensure unique interaction spots.

## Coding Patterns and Conventions

### C# Code Conventions

- **Namespace**: All classes and methods are part of the `MoveInteractionCell` namespace.
- **Class Naming**: Classes are named using PascalCase, such as `GameComponent_InteractionCellTracker`.
- **Method Naming**: Methods are named using camelCase, such as `ExposeData`.
- **Comments and Documentation**: Code is well-documented with XML comments to explain the purpose and functionality of each class and method.
- **Error Handling**: Proper error handling is implemented to ensure the mod's stability and reliability.

### XML Integration

The mod does not include any XML files. All configuration and data management are handled through C# classes and methods.

### Harmony Patching

The mod uses Harmony, a popular modding framework for RimWorld, to patch existing game methods and integrate new functionality. Key patches include:

- **Designator_Install_SelectedUpdate.Prefix**: This patch modifies the behavior of the `Designator_Install_SelectedUpdate` class to update the interaction spot of selected buildings.
- **Thing_Destroy.Prefix**: This patch ensures that the interaction spot of a destroyed building is properly reset.
- **Building_GetGizmos.Postfix**: This patch adds interaction cell gizmos to buildings, allowing players to manipulate their interaction spots.

## Suggestions for Copilot

### General Suggestions

- **Code Snippets**: Provide code snippets for common tasks, such as creating new gizmos, handling user input, and managing game components.
- **Mod Integration**: Offer examples of how to integrate new features with existing game systems using Harmony patches.
- **Debugging Tips**: Provide debugging tips and best practices for troubleshooting issues related to Harmony patches and mod integration.

### Specific Suggestions

- **Custom Equality Comparers**: Offer examples of custom equality comparers like `ReferenceEqualityComparer` for managing reference types.
- **GameComponent Management**: Provide guidance on how to create and manage custom `GameComponent` classes, such as `GameComponent_InteractionCellTracker`.
- **Interaction Spot Manipulation**: Offer code examples for rotating and resetting interaction spots, including handling user input and updating game state.

## Conclusion

The **Move Interaction Cell** mod is an excellent example of how Harmony patches can be used to enhance the functionality of RimWorld. By following the coding patterns and conventions outlined in this document, developers can create their own mods and integrate them seamlessly with the game's existing systems. GitHub Copilot can be a valuable tool in this process, providing code snippets, examples, and suggestions to help developers create high-quality mods.

## Project Solution Guidelines
- Relevant mod XML files are included as Solution Items under the solution folder named XML, these can be read and modified from within the solution.
- Use these in-solution XML files as the primary files for reference and modification.
- The `.github/copilot-instructions.md` file is included in the solution under the `.github` solution folder, so it should be read/modified from within the solution instead of using paths outside the solution. Update this file once only, as it and the parent-path solution reference point to the same file in this workspace.
- When making functional changes in this mod, ensure the documented features stay in sync with implementation; use the in-solution `.github` copy as the primary file.
- In the solution is also a project called Assembly-CSharp, containing a read-only version of the decompiled game source, for reference and debugging purposes.
- For any new documentation, update this copilot-instructions.md file rather than creating separate documentation files.


## Hard rules (must follow)
- Do NOT run commands that modify the repo (no git commit, git apply, dotnet format) unless explicitly asked.
- Prefer minimal reads: read only the smallest code region needed (around the suspicious lines).
- When mentioning SonarQube issues, automatically use the SonarQube MCP service to fetch and address issues instead of making inferred fixes without querying SonarQube first.
- When mentioning the rimworld log, automatically use the Rimworld MCP service to fetch the log.

