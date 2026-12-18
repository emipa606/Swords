# GitHub Copilot Instructions for Swords (Continued) Mod

Welcome to the Swords (Continued) mod for RimWorld. This mod is an update of the Trunkens mod and introduces a collection of legendary swords with unique attacks and effects. It is compatible with several other mods and requires certain technologies and research to create the swords. Here are some coding patterns and conventions to keep in mind when contributing to this mod.

## Mod Overview and Purpose

The Swords (Continued) mod adds a variety of legendary swords to RimWorld. These swords have unique attacks and effects that can be used in combat. The mod is compatible with several other mods and requires certain technologies and research to create the swords. The mod is designed to enhance the melee combat experience in RimWorld.

## Key Features and Systems

The Swords (Continued) mod has several key features and systems, including:

- Legendary Swords: A collection of 5 swords made by legendary craftsmiths with unique attacks and effects.
- Compatibility: The mod is compatible with several other mods, including JecsTools, Combat Extended, Supreme Melee, Sheath Your Sword, Vanilla Weapons Expanded, Vanilla Factions Expanded, Medieval Madness, Cybernetic Warfare and Special Weapons.
- Requirements: The mod requires certain technologies and research to create the swords, including a 18 Crafting skill, Medieval technology level, Book of Wisdom research, Ancestral Forge, and Inspiration: Creativity.

## Coding Patterns and Conventions

When contributing to the Swords (Continued) mod, it is important to follow certain coding patterns and conventions. These include:

- Use descriptive variable and method names.
- Follow the existing coding style and conventions.
- Use comments to explain complex code.
- Use XML comments to document XML files.
- Use consistent naming conventions for types and members.
- Use consistent spacing and indentation.
- Use consistent naming conventions for XML elements and attributes.

## XML Integration

The Swords (Continued) mod uses XML files to define various game elements such as damage types, hediffs, maneuvers, research projects, and sound effects. When contributing to the mod, it is important to follow certain XML conventions, including:

- Use consistent naming conventions for XML elements and attributes.
- Use consistent spacing and indentation.
- Use consistent capitalization for XML elements and attributes.
- Use XML comments to document XML files.
- Use XML validation tools to ensure XML files are well-formed and valid.

## Harmony Patching

The Swords (Continued) mod uses Harmony patching to modify the behavior of vanilla game code. When contributing to the mod, it is important to follow certain Harmony patching conventions, including:

- Use descriptive patch names.
- Follow the existing Harmony patching style and conventions.
- Use comments to explain complex patches.
- Use XML comments to document XML files.
- Use consistent naming conventions for patch members.
- Use consistent spacing and indentation.
- Use consistent naming conventions for XML elements and attributes.

## Suggestions for Copilot

Here are some suggestions for using GitHub Copilot with the Swords (Continued) mod:

- Use Copilot to generate code snippets that follow the coding patterns and conventions.
- Use Copilot to generate XML snippets that follow the XML conventions.
- Use Copilot to generate Harmony patches that follow the Harmony patching conventions.
- Use Copilot to generate comments and XML comments to document code and XML files.
- Use Copilot to generate unit tests for code and XML files.
- Use Copilot to generate documentation for code and XML files.

Thank you for contributing to the Swords (Continued) mod. We appreciate your help in enhancing the melee combat experience in RimWorld.

## Project Solution Guidelines
- Relevant mod XML files are included as Solution Items under the solution folder named XML, these can be read and modified from within the solution.
- Use these in-solution XML files as the primary files for reference and modification.
- The `.github/copilot-instructions.md` file is included in the solution under the `.github` solution folder, so it should be read/modified from within the solution instead of using paths outside the solution. Update this file once only, as it and the parent-path solution reference point to the same file in this workspace.
- When making functional changes in this mod, ensure the documented features stay in sync with implementation; use the in-solution `.github` copy as the primary file.
- In the solution is also a project called Assembly-CSharp, containing a read-only version of the decompiled game source, for reference and debugging purposes.
- For any new documentation, update this copilot-instructions.md file rather than creating separate documentation files.


## Temporary files

- Do not create temporary files, build output, test artifacts, or Copilot session
  folders inside the mod root.
- Store temporary artifacts under `%USERPROFILE%\CopilotTemp\[modname]`.
- Direct build and test output there as well, without changing project settings.
- Clean up task-specific temporary artifacts when finished.

## Hard rules (must follow)
- Do NOT run commands that modify the repo (no git commit, git apply, dotnet format) unless explicitly asked.
- Prefer minimal reads: read only the smallest code region needed (around the suspicious lines).
- Use SonarQubeMCP to query SonarQube issues and quality gates for this project before addressing SonarQube findings.
- Use RimworldMCP to inspect RimWorld logs, exceptions, loaded mods, and game definitions when relevant.
- Use ModIssuesMCP's `get_mod_issues` tool to retrieve this mod's Trello issues when requested. Pass the absolute mod root containing `About\About.xml` as `mod_path`, not the `Source` folder; if unsure, ask the user. Check the freshness metadata; cached issues may not be current.
- MCP tools may require enabling or approval in Visual Studio. Report unavailable tools or errors rather than guessing results.

