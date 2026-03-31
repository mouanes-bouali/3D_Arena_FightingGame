# Home Page System - Simple Setup Guide

This folder contains a simple home page and death screen system for your Unity fighting game.

## Files Overview

### 1. HomePageManager.cs
- **Purpose**: Manages the main menu UI
- **Features**: Play button, Exit button, scene loading
- **Usage**: Attach to a Canvas in your main menu scene

### 2. DeathScreenManager.cs  
- **Purpose**: Manages the death screen UI
- **Features**: Replay button, Exit button, game pausing
- **Usage**: Attach to a Canvas in your game scene

### 3. DeathScreenSetup.cs
- **Purpose**: Integrates the death screen with your CharacterBase system
- **Features**: Listens for CharacterBase.OnCharacterDied events
- **Usage**: Attach to your main camera or a manager object in your game scene

## Setup Instructions

### Main Menu Scene Setup

1. **Create a new scene** called "MainMenu"
2. **Add a Canvas** to the scene
3. **Add HomePageManager** component to the Canvas
4. **Create UI buttons** for Play and Exit
5. **Assign the buttons** in the HomePageManager inspector
6. **Set the Game Scene Name** to your game scene name (e.g., "GameScene")

### Game Scene Setup

1. **Add a Canvas** to your game scene
2. **Add DeathScreenManager** component to the Canvas
3. **Create a death screen panel** with Replay and Exit buttons
4. **Assign the panel and buttons** in the DeathScreenManager inspector
5. **Add DeathScreenSetup** to your main camera or a manager object
6. **Assign the DeathScreenManager and Player Character** in the inspector

## UI Requirements

### Main Menu UI
- Play Button (Button component)
- Exit Button (Button component)

### Death Screen UI  
- Death Screen Panel (GameObject with CanvasRenderer)
- Replay Button (Button component)
- Exit Button (Button component)

## Scene Names

- **Main Menu Scene**: "MainMenu" (default)
- **Game Scene**: "GameScene" (default) - change in inspector as needed

## Character Integration

The system automatically integrates with your existing CharacterBase class:
- Listens to `CharacterBase.OnCharacterDied` static event
- Shows death screen when player dies
- Pauses/unpauses game time appropriately

## Usage Notes

- The death screen pauses the game when shown
- The replay button reloads the current game scene
- The exit button returns to the main menu
- All scripts include proper error handling and debug logging
- Event listeners are properly cleaned up in OnDestroy

## Testing

1. Create your main menu scene with HomePageManager
2. Create your game scene with DeathScreenManager and DeathScreenSetup
3. Set up your UI elements and assign references in the inspector
4. Test the flow: Main Menu → Game → Death → Replay/Exit