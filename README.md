# Interaction-System

## What it contain
To be able to interact with [E] , long press [E], and alt interact with [F]
a interface class by which you can add you custom logic to interactable object. and use the function like OnLookStart() , and OnLookEnd() to even display a outline or a highlight it.
UI text (with typing animations) different for different objects.
pick up system
and a Demo with Demo script displaying some of it use cases.

## Where to use it
It can used in any first person game which needs some kind of interaction such as (horror games or simulator games.)

### Demo : [Demo Link](https://play.unity.com/en/games/8e7e0c65-b4f4-486b-b8fa-c4067d4a851b/v101)

https://github.com/user-attachments/assets/2a88e1b2-ffea-40f9-ab91-8ab57f9f48c3

## Installation (Recommended Imports to `Assets/`)
1. Go to the [Releases](https://github.com/JADU-developer/Interaction-System/releases) page on the right side of this repository.
2. Download the latest `Interaction System v1.0.1.unitypackage` file.
3. Double-click the downloaded file, drag it into your Unity project, or go to **Assets > Import Package > Custom Package...** in Unity.
4. Click **Import**. It will be added directly to `Assets/JADU GameStudio/Interaction System`.

## User Guide
- Add `InteractionSystem.cs` script on the player and assign `PlayerCam` and `interactionLayer`
- And if you want to add interaction text in the UI, you can add `InteractionSystemUI.cs` script on the canvas and assign `interactionSystem` , `InteractionContainer` and `InteractionText` you can see the Demo scene for the more detail view of the setup
- Now you are all set to make your own logic for object which can interact using the `IInteractable` interface this interface provide you with the functions like 
  - `Interact(Transform player);` which is called by `InteractionSystem.cs` when player click [E] while looking at this object
  - `AltInteract(Transform player);` this is called when player click [F] while looking at the object
  - `HoldInteract(Transform player,float HoldTime);` It is called when player hold [E] for more than `holdInteractStartThreshold` which is 0.2f by defalut
  - `HoldInteractEnd(Transform player);` it is called when player release [E] after `HoldInteraction()`
  - `LookStart();` It is called when Player looks at the object 
  - `LookEnd();` it is called when player stop looking at the object
  - `GetInteractionText();` this function is used by `InteractionSystemUI.cs` to show the interaction text in the UI
> [!IMPORTANT]
> The interactable object should have collider and should be on the `InteractionLayer`

</br>
</br>


> **Disclosure:** No generative AI tools were used
