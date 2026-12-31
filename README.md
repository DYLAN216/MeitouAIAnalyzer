# Meitou AI Analyzer

A Meitou code mod for inspecting and understanding the game's AI runtime, with a visual interface for exploring character-level and squad-level state. The long-term goal is to make currently opaque AI state easier to inspect and, where Meitou exposes safe command paths, modify.

## Project status

This repository is the dedicated home for Meitou AI Analyzer. The current project is a minimal loadable mod scaffold; runtime capture, UI integration, and write operations still need to be implemented and verified against the pinned Meitou engine APIs. Do not assume that an exposed setter is a safe runtime mutation path.

## Baseline

- Meitou baseline: v0.57.0
- Engine reference: `Meitou-Modding-Ecosystem/MeitouClientSandbox`
- Target framework: .NET 11
- Mod project: `MeitouAIAnalyzer/MeitouAIAnalyzer.csproj`
- Manifest: `MeitouAIAnalyzer/meitou.json`

## Development

1. Clone this repository with submodules:
   `git clone --recurse-submodules https://github.com/DYLAN216/MeitouAIAnalyzer.git`
2. If the submodules were not initialized:
   `git submodule update --init --recursive`
3. Open `MeitouMod.slnx` in Visual Studio or build with the .NET 11 SDK.
4. Follow [docs/local-development.md](docs/local-development.md) for engine setup and local deployment.

## Architecture principles

- Keep the analyzer independent from gameplay mods such as Stealth Rebalanced.
- Read runtime state on a verified simulation-safe path and publish immutable snapshots to UI.
- Never retain mutable world, character, AI, squad, or frame objects across callbacks.
- Route mutations through documented Meitou commands and verify application from a later snapshot.
- Distinguish character-level AI state, squad blackboard state, queued orders, persistent jobs, running tasks, and chooser decision traces.

## Repository infrastructure

The repository retains the Meitou template's engine and build tooling, submodules, reference checks, and branch workflows. Project-specific workflows and documentation should refer only to Meitou AI Analyzer.
