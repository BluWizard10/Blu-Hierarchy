# [1.15.2]
- VRCFury Components actually has a logo now!
  - Logo was fetched from the favicon on VRCFury's updated official website, `vrcfury.com`.

# [1.15.1]
- Reverted changed VRC-specific component icons back to the blue-colored versions.

# [1.15.0]
- **Added Duplicate Component Grouping**
  - When a GameObject has more than one Component of the same type, they now collapse into a single icon with a count showing how many more there are.
  - Hovering over the collapsed icon expands them back to their true positions. Collapses again when not hovering them.
  - Selected GameObjects stay expanded so that the developer can inspect them carefully.
  - Enabled by default. Can be turned off by toggling `Tools -> BluWizard LABS -> Enhanced Hierarchy Settings -> Group Duplicate Components`.
- Updated Component Icons.
- Fixed an issue with Components being toggleable when the script doesn't support a `Start`, `Update`, or `OnEnable` function.
- Dropped support for Unity 2019 and 2020.

# [1.14.3]
- Added icons for new VRC components introduced in VRChat SDK 3.10.6.
- Added more icons for known BasisVR components. Will add more later!
- Improved VRC Constraint icons for better clarity. They look a lot better now.

# [1.14.2]
- Added some icons for known BasisVR components.

# [1.14.1]
- Nothing in this release for now. The only change is that SHA256 Checksums are now generated on released packages starting with this one.

# [1.14.0]
- **Added Alternating Rows**
  - Applies a subtle grayscale tint to every other row, like a spreadsheet.
  - Enable this feature by toggling `Tools -> BluWizard LABS -> Enhanced Hierarchy Settings -> Tint Grayscale per Row`.

# [1.12.1]
- Fixed support for Unity 6.3 and newer.
- Added Icons for Resonite SDK components.

# [1.12.0]
- **Added Rounded Rectangle renderer for Tags and Layers**
  - This is a fancy pill-shaped rectangle with rounded corners that is used for the Tags and Layers appearance in the Hierarchy. They are colored based on relevance in the SDK and use neutral colorings for all other Tags and/or Layers.
  - Text is automatically contrasted based on the color used.
- Removed Unity Layer Icons, changed to graphical Text display.
  - *I've decided that Icons cannot be recognized well without a Tooltip. While I would add one, I think it's better if the text shows instead, as stated above. So, this update introduces that change.*

# [1.11.0]
- **Added Relationship Lines.**
  - *This was highly requested! After so much trial and error, I have finally designed a solution that looks clean and functions reliably. Enjoy!*
  - This feature draws a tiny line of 1 pixel wide that shows the relationship between parents and children objects.
  - Enabled by default. Can be toggled off in Settings via `Tools -> BluWizard LABS -> Enhanced Hierarchy Settings -> Show Relationship Lines`.

# [1.10.7]
- Added Icon for Box shape VRC Contacts, introduced in SDK 3.10.4.
- Added Version Define to prevent breaking scripts on older SDK versions, due to the introduction of Box shape VRC Contacts.
- Re-done Layer Icon logic. Somehow it was still not loading the icons in the way I intended in the first place.
- Replaced all Layer Icons with new ones.
- Removed Vertical Line that appeared for Layer Icons.

# [1.10.6]
- Added Icon for FaceEmo components.

# [1.10.5]
- Fixed a bug where non-visible Sub Scenes show Scene Header buttons when only one is visible.
  - *NDMF users rejoice!*

# [1.10.4]
- Optimized the drawing of Component Icons to save on performance. Should be very minimal RAM cost.

# [1.10.3]
- Added Icons for VRM users (but really, you should be using Warudo instead).

# [1.10.2]
- Re-added `#if VRC_SDK_VRCSDK3` for `using VRC.SDK3.Dynamics.PhysBone.Components;` to prevent breaking the script in non-VRChat projects.

# [1.10.1]
- Added Icon for `VRC Raycast` component, introduced in VRChat SDK 3.10.3.

# [1.10.0]
- Full release. See `10.0.0-beta.x` changelogs below for the complete changes.

# [1.10.0-beta.4]
- Added `try{}catch{}` to avoid InvalidOperationException on Play Mode Change.

# [1.10.0-beta.3]
- Fixed bug with Hierarchy breaking on switch to Play Mode.

# [1.10.0-beta.2]
- Added Buttons to the Scene Header when more than 1 Scene is in the project.
  - `Load/Unload Scene` button toggles the Scene to be Loaded or Unloaded on click.
  - `Set Active` button will make a Scene be set as the Active Scene. Button only appears for Scenes that are not currently set as Active.
  - *Dev Note: I had to use a very cursed method to draw the buttons since Scene Headers are not treated as an object. It would have been even more cursed to use System.Reflection, but thankfully I avoided that!*

# [1.10.0-beta.1]
- Reorganized all code to allow modularity. This should make adjusting code and adding features far easier in the near future.

# [1.9.1]
- Fixed Workflow Dispatch to exclude .git directories.

# [1.9.0]
- Changed Icon logic to a more optimized `switch (typeName) {}` statement method.
- Changed Settings Panel: Removed panel and moved them into a dropdown-menu format under `Tools/BluWizard Labs/Enhanced Hierarchy Settings/`.
- Added setting to show Icons in Play Mode. Off by default.
- Adjusted contrast on some Icons for better consistency.
- File-like Icons have rounded corners now.
- New Icons added for recently-added VRC Components.

# [1.8.2]
- Added Icon for VRCFury Debug Info component. Only seen on Editor Test Copies of VRCFury-built Avatars.

# [1.8.1]
- Updated Udon Behaviour icon and added icon for Udon Sharp Behaviours.

# [1.8.0]
- The GameObject Toggles now support "Drag-to-Toggle", a power user feature that allows you to drag to toggle multiple GameObjects at once. Enabled by default.
  - To activate the function, hold ALT on your keyboard.
- Added button in Settings that resets all settings to the defaults.

# [1.7.3]
- Added Tooltips when hovering over component icons. Will read the name of the component when hovered.

# [1.7.2]
- Added Warning icon for GameObjects that contain Missing Scripts.
- Added `changelogUrl` argument to the package.json. This allows ALCOM (and future Creator Companion versions) to directly link to my changelogs.

# [1.7.1]
- Added Layer Icon for `Item`, introduced in SDK 3.8.2.
- Updated Settings Panel with Tooltips to explain what the setting will do.
- Added setting that can Show/Hide the GameObject checkbox in the Hierarchy, because someone wanted that.
- Changed location of Settings panel back to `Tools/BluWizard LABS/Enhanced Hierarchy Settings`

# [1.7.0]
- Added icon for VRCPerPlatformOverrides component.

# [1.6.0]
- Component Icons no longer overlap text in the Hierarchy! Any icons that overlap the GameObject's name will now be faded away.

# [1.5.2]
- Potential fix of a memory leak on Theme Change.
- Updated more Icons.

# [1.5.1]
- Added new Icons for VRCFury SPS Components and Global Colliders.

# [1.5.0]
- Added alternate Icons so that they are all easier to see in both the Unity Light and Dark Themes.
- Script has been updated with `isDarkTheme` parameter to detect these changes.

# [1.4.0]
- Updated VRC Component Icons with neutral flat colors. This should make them slightly easier to see in both the Unity Light Theme and Dark Theme.
- Changed the name of `BluHierarchy Settings` to `Enhanced Hierarchy Settings`. This is only a visual change. Everything else remains the same.

# [1.2.0]
- Components that have the `HideFlags.HideInInspector` argument in the Script will now be hidden by default. This fixes a bug where those hidden Components were exposed in the Hierarchy when they were not supposed to.
  - You can show them again in the Hierarchy by toggling "Show Hidden Components" in the Enhanced Hierarchy Settings, if for some weird reason you want to see them.

# [1.1.0]
- Redesigned ALL icons for better clarity on the Hierarchy. The edgy file-like icons were getting a bit old...
- Added icon for d4rkAvatarOptimizer.

# [1.0.1]
- Changed Menu Settings location to it's own dedicated area in the Unity Menu Bar, instead of inside `Tools`.

# [1.0.0]
- Now going 1.0! Package was also renamed to coincide with the other Packages.
- Re-designed icons for VRC Constraint Components for visual clarity and to better differentiate between Unity vs VRC Constraints. The other ones were kind of messy to begin with...

# [0.7.0]
- Added Icons for the new VRC Constraint Components.

# [0.6.1]
- Added Icons for the new Unity Layers exposed by the latest VRChat SDK.

# [0.6.0]
- Added the `GameObject -> Copy Path` option to test the usage of copying the Hierarchy path of a GameObject to the clipboard.

# [0.5.0]
- Slightly widened all custom Component Icons for display clarity.
- Changed Udon Behaviour Component icon to something that I think looked better when representing either an Udon Graph or an UdonSharp Component.
- Added icon for the `VRCHeadChop` Component introduced in SDK 3.5.2.

# [0.4.2]
- Added isPlaying check to prevent icons and GUI changes from loading while in Play Mode. This should optimize performance.

# [0.4.1]
- Fixed a bug where the Layer Icons would never load when Unity is relaunched. It is refreshing the Icons with the most dirtiest method I could think of.

# [0.4.0]
- Added Icons for VRChat-specific Layers that is appended next to the Component Icons. It is Off by default.
  - Enable this feature by Toggling On `Show Layer Icon` under `Tools -> BluWizard LABS -> Enhanced Hierarchy Settings` in Unity.
  - *Icon will only show if the GameObject is on a specific Layer other than the Default Layer.*

# [0.3.0]
- Changed some Icons, again. Created a consistent look.
- Added more new Icons.
- Fixed missing #if statements.

# [0.2.2]
- Changed some Icons for better visibility in the Hierarchy.
- Added new Icons for common Components such as Bakery

# [0.2.1]
- Fixed Icon for VRCFury Component.

# [0.2.0]
- Added Custom Icons for VRChat SDK Components.
- Added Custom Icon for VRCFury Component.