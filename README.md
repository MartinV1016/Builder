# RPG Character Planner

**RPG Character Planner** is a desktop application developed as a diploma project. Its purpose is to provide a configurable environment for creating and managing RPG character and equipment builds, applying modifications, and calculating their resulting statistics.

## Overview

The application allows users to select an entity, view its base statistics, and customize its configuration by applying compatible modifications (mods).

Each mod can contain one or more effects that modify specific statistics, either through flat value increases or percentage-based changes. The application calculates the resulting statistics based on the selected entity and its applied modifications.

The project is designed with modularity in mind, with the intention of supporting different games through game-specific entities, data, and modification rules without requiring fundamental changes to the application's core functionality.

## Current Features

- Entity selection and categorization
- Display of entity statistics
- Mod selection based on entity compatibility
- Adding and removing mods from a build
- Support for flat and percentage-based stat modifiers
- Automatic recalculation of modified statistics
- DPS calculation using relevant combat statistics

## Technology

- **Language:** C#
- **Framework:** .NET / WPF
- **UI:** XAML
- **Application type:** Windows desktop application

## Project Status

This project is currently a functional prototype developed to demonstrate the core concept and calculation functionality of the proposed application.

Further development may include:

- Build saving and loading
- Expanded game-specific data and rules
- Additional calculation systems
- Improved user interface functionality

---

*Developed as part of a diploma project.*
